using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ExpenseTrackerApp.Tests.Services;

public sealed class AdminSeedServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _provider;

    public AdminSeedServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(_connection));
        services
            .AddIdentityCore<IdentityUser>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredUniqueChars = 1;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task MissingConfigurationDoesNotCreateAdmin()
    {
        using var scope = _provider.CreateScope();
        var service = CreateSeedService(scope.ServiceProvider, new Dictionary<string, string?>());

        await service.SeedAsync();

        await AssertNoAdminAsync(scope.ServiceProvider);
    }

    [Fact]
    public async Task InvalidPasswordDoesNotCreateAdmin()
    {
        using var scope = _provider.CreateScope();
        var service = CreateSeedService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "admin@example.com",
            ["InitialAdmin:Password"] = "short"
        });

        await service.SeedAsync();

        await AssertNoAdminAsync(scope.ServiceProvider);
    }

    [Fact]
    public async Task ExistingUserEmailIsNotPromotedToAdmin()
    {
        using var scope = _provider.CreateScope();
        var service = CreateSeedService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "existing@example.com",
            ["InitialAdmin:Password"] = "ValidPassword1!"
        });
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await userManager.CreateAsync(new IdentityUser
        {
            UserName = "existing@example.com",
            Email = "existing@example.com"
        });

        await service.SeedAsync();

        var existing = await userManager.FindByEmailAsync("existing@example.com");
        Assert.NotNull(existing);
        Assert.False(await userManager.IsInRoleAsync(existing, AdminSeedService.AdminRole));
    }

    [Fact]
    public async Task ValidConfigurationCreatesOneAdminIdempotently()
    {
        using var scope = _provider.CreateScope();
        var service = CreateSeedService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "admin@example.com",
            ["InitialAdmin:Password"] = "ValidPassword1!"
        });

        await service.SeedAsync();
        await service.SeedAsync();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var admins = await userManager.GetUsersInRoleAsync(AdminSeedService.AdminRole);

        Assert.Single(admins);
        Assert.Equal("admin@example.com", admins[0].Email);
        Assert.True(await roleManager.RoleExistsAsync(AdminSeedService.AdminRole));
        Assert.True(await roleManager.RoleExistsAsync(AdminSeedService.UserRole));
    }

    [Fact]
    public void PasswordPolicyRequiresApprovedComplexity()
    {
        var options = Options.Create(new IdentityOptions());
        options.Value.Password.RequiredLength = 12;
        options.Value.Password.RequireDigit = true;
        options.Value.Password.RequireLowercase = true;
        options.Value.Password.RequireUppercase = true;
        options.Value.Password.RequireNonAlphanumeric = true;

        using var scope = _provider.CreateScope();
        var service = CreateSeedService(
            scope.ServiceProvider,
            new Dictionary<string, string?>(),
            options);

        Assert.True(service.IsPasswordValid("ValidPassword1!"));
        Assert.False(service.IsPasswordValid("short"));
        Assert.False(service.IsPasswordValid("lowercaseonly1"));
        Assert.False(service.IsPasswordValid("NOLOWERCASE1"));
    }

    private static AdminSeedService CreateSeedService(
        IServiceProvider provider,
        Dictionary<string, string?> values,
        IOptions<IdentityOptions>? identityOptionsOverride = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        return new AdminSeedService(
            provider.GetRequiredService<ApplicationDbContext>(),
            configuration,
            provider.GetRequiredService<ILogger<AdminSeedService>>(),
            identityOptionsOverride ?? provider.GetRequiredService<IOptions<IdentityOptions>>(),
            provider.GetRequiredService<RoleManager<IdentityRole>>(),
            provider.GetRequiredService<UserManager<IdentityUser>>());
    }

    private async Task AssertNoAdminAsync(IServiceProvider provider)
    {
        var userManager = provider.GetRequiredService<UserManager<IdentityUser>>();
        var admins = await userManager.GetUsersInRoleAsync(AdminSeedService.AdminRole);
        Assert.Empty(admins);
    }

    public void Dispose()
    {
        _provider.Dispose();
        _connection.Dispose();
    }
}
