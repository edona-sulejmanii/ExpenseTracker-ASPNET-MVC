using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using ExpenseTrackerApp.Controllers;
using Xunit;

namespace ExpenseTrackerApp.Tests.Controllers;

public sealed class ExpensesAuthorizationTests
{
    [Theory]
    [InlineData("Create")]
    [InlineData("Edit")]
    [InlineData("Delete")]
    [InlineData("DeleteConfirmed")]
    public void ProtectedExpenseActionsRequireAuthorization(string methodName)
    {
        var methods = typeof(ExpensesController).GetMethods(
            BindingFlags.Instance | BindingFlags.Public);
        var matches = methods
            .Where(item => item.Name == methodName)
            .ToArray();
        Assert.NotEmpty(matches);
        Assert.All(matches, method =>
            Assert.Contains(method.GetCustomAttributes<AuthorizeAttribute>(), _ => true));
    }
}
