using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTrackerApp.Tests.Controllers;

public sealed class ExpensePrivacyTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _db;

    public ExpensePrivacyTests()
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
    public async Task PublicListDoesNotReturnOwnerNavigation()
    {
        _db.Users.Add(new IdentityUser
        {
            Id = "owner-id",
            UserName = "owner"
        });
        await _db.SaveChangesAsync();
        var expense = new Expense
        {
            Description = "Test",
            Amount = 10,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = "owner-id"
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var controller = new ExpenseTrackerApp.Controllers.ExpensesController(_db);
        var result = await controller.Index(null, null, null, null, null);
        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ExpenseIndexViewModel>(view.Model);
        Assert.All(model.Expenses, item => Assert.Null(item.Owner));
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
