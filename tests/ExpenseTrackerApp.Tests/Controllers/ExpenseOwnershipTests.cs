using ExpenseTrackerApp.Controllers;
using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTrackerApp.Tests.Controllers;

public sealed class ExpenseOwnershipTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _db;

    public ExpenseOwnershipTests()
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
    public async Task OwnerCanEditOwnExpense()
    {
        _db.Users.Add(new IdentityUser { Id = "owner-1", UserName = "owner1" });
        await _db.SaveChangesAsync();
        var expense = new Expense
        {
            Description = "Vet",
            Amount = 10,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = "owner-1"
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var controller = new ExpensesController(_db);
        controller.ControllerContext.HttpContext =
            new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.HttpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, "owner-1") },
                "Test"));

        var result = await controller.Edit(expense.Id);

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task UserCannotEditAnotherUsersExpense()
    {
        _db.Users.AddRange(
            new IdentityUser { Id = "owner-1", UserName = "owner1" },
            new IdentityUser { Id = "owner-2", UserName = "owner2" });
        await _db.SaveChangesAsync();
        var expense = new Expense
        {
            Description = "Tjetri",
            Amount = 10,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = "owner-2"
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var controller = new ExpensesController(_db);
        controller.ControllerContext.HttpContext =
            new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.HttpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, "owner-1") },
                "Test"));

        var result = await controller.Edit(expense.Id);

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task AdminCanEditAnotherUsersExpense()
    {
        _db.Users.AddRange(
            new IdentityUser { Id = "owner-2", UserName = "owner2" });
        await _db.SaveChangesAsync();
        var expense = new Expense
        {
            Description = "Tjetri",
            Amount = 10,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = "owner-2"
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var controller = new ExpensesController(_db);
        controller.ControllerContext.HttpContext =
            new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.HttpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "admin-1"),
                    new Claim(ClaimTypes.Role, "Admin")
                },
                "Test"));

        var result = await controller.Edit(expense.Id);

        Assert.IsType<ViewResult>(result);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
