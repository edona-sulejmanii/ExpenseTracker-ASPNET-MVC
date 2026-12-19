using ExpenseTrackerApp.Controllers;
using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApp.Tests.Controllers;

public sealed class ExpensesPublicTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _dbContext;

    public ExpensesPublicTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new ApplicationDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task IndexIsAccessibleWithoutAuthenticationAndReturnsExpenses()
    {
        _dbContext.Expenses.AddRange(
            new Expense
            {
                Description = "Kafe",
                Amount = 300,
                Category = "Ushqim",
                Date = new DateTime(2026, 12, 14)
            },
            new Expense
            {
                Description = "Transport",
                Amount = 600,
                Category = "Transport",
                Date = new DateTime(2026, 12, 10)
            });
        await _dbContext.SaveChangesAsync();

        var controller = new ExpensesController(_dbContext);
        var result = await controller.Index(null, null, null);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ExpenseIndexViewModel>(view.Model);
        Assert.Equal(2, model.Expenses.Count);
        Assert.Equal(900, model.Total);
    }

    [Fact]
    public async Task PublicIndexDoesNotExposeOwnerInformation()
    {
        _dbContext.Users.Add(new IdentityUser
        {
            Id = "private-owner-id",
            UserName = "owner@example.com",
            Email = "owner@example.com"
        });
        await _dbContext.SaveChangesAsync();

        _dbContext.Expenses.Add(new Expense
        {
            Description = "Kafe",
            Amount = 300,
            Category = "Ushqim",
            Date = new DateTime(2026, 12, 14),
            OwnerId = "private-owner-id"
        });
        await _dbContext.SaveChangesAsync();

        var controller = new ExpensesController(_dbContext);
        var result = await controller.Index(null, null, null);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ExpenseIndexViewModel>(view.Model);
        var expense = Assert.Single(model.Expenses);
        Assert.Null(expense.Owner);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
