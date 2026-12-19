using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTrackerApp.Tests.Services;

public sealed class StartupInitializationTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _provider;

    public StartupInitializationTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(_connection));
        services
            .AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        services.AddScoped<AdminSeedService>();
        services.AddScoped<ExpenseOwnershipService>();
        services.AddScoped<StartupInitializationService>();

        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task StartupServicesAreRegistered()
    {
        await using var scope = _provider.CreateAsyncScope();

        Assert.NotNull(scope.ServiceProvider.GetService<AdminSeedService>());
        Assert.NotNull(scope.ServiceProvider.GetService<ExpenseOwnershipService>());
        Assert.NotNull(scope.ServiceProvider.GetService<StartupInitializationService>());
    }

    [Fact]
    public async Task MissingConfigurationDoesNotTransferNullOwnerExpenses()
    {
        await using var scope = _provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Expenses.Add(new Expense
        {
            Description = "Pa pronar",
            Amount = 1,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = null
        });
        await db.SaveChangesAsync();

        var startup = scope.ServiceProvider.GetRequiredService<StartupInitializationService>();
        await startup.InitializeAsync();

        Assert.All(await db.Expenses.ToListAsync(), expense =>
            Assert.Null(expense.OwnerId));
    }

    [Fact]
    public async Task ValidSeedTransfersNullOwnerExpensesAfterSeed()
    {
        await using var scope = _provider.CreateAsyncScope();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["InitialAdmin:Email"] = "admin@example.com",
                ["InitialAdmin:Password"] = "ValidPassword1!"
            })
            .Build();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("User"));

        db.Expenses.Add(new Expense
        {
            Description = "Pa pronar",
            Amount = 1,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = null
        });
        await db.SaveChangesAsync();

        var adminSeed = new AdminSeedService(
            db,
            configuration,
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<AdminSeedService>>(),
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<IdentityOptions>>(),
            roleManager,
            scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>());

        var ownership = new ExpenseOwnershipService(
            db,
            configuration,
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<ExpenseOwnershipService>>(),
            scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>());

        var startup = new StartupInitializationService(adminSeed, ownership);
        await startup.InitializeAsync();

        var expense = await db.Expenses.SingleAsync();
        Assert.False(string.IsNullOrWhiteSpace(expense.OwnerId));
    }

    public void Dispose()
    {
        _provider.Dispose();
        _connection.Dispose();
    }
}
