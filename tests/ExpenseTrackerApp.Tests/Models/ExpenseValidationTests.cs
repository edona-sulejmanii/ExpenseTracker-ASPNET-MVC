using System.ComponentModel.DataAnnotations;
using ExpenseTrackerApp.Models;

namespace ExpenseTrackerApp.Tests.Models;

public sealed class ExpenseValidationTests
{
    [Fact]
    public void ValidExpensePassesValidation()
    {
        var expense = new Expense
        {
            Description = "Test",
            Amount = 10,
            Category = "Test",
            Date = DateTime.UtcNow
        };

        Assert.Empty(Validate(expense));
    }

    [Theory]
    [InlineData("", "Test", 10)]
    [InlineData("Test", "", 10)]
    [InlineData("Test", "Test", 0)]
    public void InvalidExpenseFailsValidation(string description, string category, decimal amount)
    {
        var expense = new Expense
        {
            Description = description,
            Amount = amount,
            Category = category,
            Date = DateTime.UtcNow
        };

        Assert.NotEmpty(Validate(expense));
    }

    private static IReadOnlyCollection<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}
