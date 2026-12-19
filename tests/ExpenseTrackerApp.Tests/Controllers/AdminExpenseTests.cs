using ExpenseTrackerApp.Controllers;
using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTrackerApp.Tests.Controllers;

public sealed class AdminExpenseTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _db;

    public AdminExpenseTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new ApplicationDbContext(options);
        _db.Database.EnsureCreated();
    }

    [Fact]
    public async Task AdminCanEditCrossOwnerExpense()
    {
        _db.Users.Add(new IdentityUser { Id = "owner-a", UserName = "owner-a" });
        await _db.SaveChangesAsync();
        var expense = new Expense
        {
            Description = "Admin",
            Amount = 20,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = "owner-a"
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var controller = CreateController("admin", "Admin");
        var result = await controller.Edit(expense.Id);

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task NormalUserCannotEditCrossOwnerExpense()
    {
        _db.Users.Add(new IdentityUser { Id = "owner-a", UserName = "owner-a" });
        await _db.SaveChangesAsync();
        var expense = new Expense
        {
            Description = "Admin",
            Amount = 20,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = "owner-a"
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var controller = CreateController("owner-b", "User");
        var result = await controller.Edit(expense.Id);

        Assert.IsType<ForbidResult>(result);
    }

    private ExpensesController CreateController(string userId, string role)
    {
        var controller = new ExpensesController(_db);
        controller.ControllerContext.HttpContext =
            new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.HttpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Role, role)
                },
                "Test"));
        return controller;
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
