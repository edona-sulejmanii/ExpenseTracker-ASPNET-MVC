using System.ComponentModel.DataAnnotations;
using ExpenseTrackerApp.Models;

namespace ExpenseTrackerApp.Tests.Controllers;

public sealed class AccountTests
{
    [Fact]
    public void RegisterViewModelRequiresValidValues()
    {
        var model = new RegisterViewModel
        {
            Email = "invalid",
            Password = "short",
            ConfirmPassword = "different"
        };

        var results = Validate(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void RegisterViewModelAcceptsMatchingStrongPassword()
    {
        var model = new RegisterViewModel
        {
            Email = "user@example.com",
            Password = "ValidPassword1!",
            ConfirmPassword = "ValidPassword1!"
        };

        var results = Validate(model);

        Assert.Empty(results);
    }

    [Fact]
    public void LoginViewModelRequiresEmailAndPassword()
    {
        var model = new LoginViewModel();
        var results = Validate(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LoginViewModelAcceptsValidValues()
    {
        var model = new LoginViewModel
        {
            Email = "user@example.com",
            Password = "ValidPassword1!"
        };

        Assert.Empty(Validate(model));
    }

    private static IReadOnlyCollection<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}
