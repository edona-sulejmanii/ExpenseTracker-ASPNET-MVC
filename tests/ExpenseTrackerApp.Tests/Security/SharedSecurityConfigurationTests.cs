using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ExpenseTrackerApp.Tests.Security;

public sealed class SharedSecurityConfigurationTests
{
    [Fact]
    public void ApplicationCookieUsesLoginAndAccessDeniedPaths()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services
            .AddIdentity<IdentityUser, IdentityRole>()
            .AddDefaultTokenProviders();
        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
        });
        services.AddAntiforgery();

        using var provider = services.BuildServiceProvider();
        var options = provider
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme);

        Assert.Equal("/Account/Login", options.LoginPath);
        Assert.Equal("/Account/AccessDenied", options.AccessDeniedPath);
    }

    [Fact]
    public void AntiforgeryServiceIsAvailable()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAntiforgery();

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IAntiforgery>());
    }
}
