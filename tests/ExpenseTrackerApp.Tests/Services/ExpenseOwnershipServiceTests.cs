using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseTrackerApp.Tests.Services;

public sealed class ExpenseOwnershipServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _provider;

    public ExpenseOwnershipServiceTests()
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
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task StartupTransferMovesAllNullOwnerExpenses()
    {
        await using var scope = _provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await roleManager.CreateAsync(new IdentityRole("Admin"));
        var admin = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        await userManager.CreateAsync(admin);
        await userManager.AddToRoleAsync(admin, "Admin");

        db.Expenses.AddRange(
            Expense("Kafe"),
            Expense("Transport"));
        await db.SaveChangesAsync();

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "admin@example.com"
        });

        var result = await service.TransferNullOwnerExpensesAfterSeedAsync(admin);

        Assert.Same(admin, result);
        Assert.All(await db.Expenses.ToListAsync(), expense =>
            Assert.Equal(admin.Id, expense.OwnerId));
    }

    [Fact]
    public async Task ConfiguredEmailRequiresMatchingActiveAdmin()
    {
        await using var scope = _provider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var first = new IdentityUser { UserName = "first@example.com", Email = "first@example.com" };
        var account = new IdentityUser { UserName = "account@example.com", Email = "account@example.com" };
        await userManager.CreateAsync(first);
        await userManager.CreateAsync(account);
        await userManager.AddToRoleAsync(first, "Admin");

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "missing@example.com"
        });

        var recipient = await service.ResolveAccountDeletionRecipientAsync(account.Id);

        Assert.Null(recipient);
    }

    [Fact]
    public async Task SingleAdminWithoutConfiguredEmailIsSelected()
    {
        await using var scope = _provider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        var account = new IdentityUser { UserName = "account@example.com", Email = "account@example.com" };
        await userManager.CreateAsync(admin);
        await userManager.CreateAsync(account);
        await userManager.AddToRoleAsync(admin, "Admin");

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>());
        var recipient = await service.ResolveAccountDeletionRecipientAsync(account.Id);

        Assert.NotNull(recipient);
        Assert.Equal(admin.Id, recipient.Id);
    }

    [Fact]
    public async Task MultipleAdminsWithoutConfiguredEmailRefuseSelection()
    {
        await using var scope = _provider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin1 = new IdentityUser { UserName = "admin1@example.com", Email = "admin1@example.com" };
        var admin2 = new IdentityUser { UserName = "admin2@example.com", Email = "admin2@example.com" };
        var account = new IdentityUser { UserName = "account@example.com", Email = "account@example.com" };
        await userManager.CreateAsync(admin1);
        await userManager.CreateAsync(admin2);
        await userManager.CreateAsync(account);
        await userManager.AddToRoleAsync(admin1, "Admin");
        await userManager.AddToRoleAsync(admin2, "Admin");

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>());
        var recipient = await service.ResolveAccountDeletionRecipientAsync(account.Id);

        Assert.Null(recipient);
    }

    [Fact]
    public async Task AdminAccountWithMultipleAdminsAndNoConfiguredEmailRefusesDeletion()
    {
        await using var scope = _provider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin1 = new IdentityUser { UserName = "admin1@example.com", Email = "admin1@example.com" };
        var admin2 = new IdentityUser { UserName = "admin2@example.com", Email = "admin2@example.com" };
        await userManager.CreateAsync(admin1);
        await userManager.CreateAsync(admin2);
        await userManager.AddToRoleAsync(admin1, "Admin");
        await userManager.AddToRoleAsync(admin2, "Admin");

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>());
        var recipient = await service.ResolveAccountDeletionRecipientAsync(admin1.Id);

        Assert.Null(recipient);
    }

    [Fact]
    public async Task FinalActiveAdminCannotBeDeleted()
    {
        await using var scope = _provider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        await userManager.CreateAsync(admin);
        await userManager.AddToRoleAsync(admin, "Admin");

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "admin@example.com"
        });
        var result = await service.TransferExpensesAndDeleteAccountAsync(admin);

        Assert.False(result);
        Assert.NotNull(await userManager.FindByIdAsync(admin.Id));
    }

    [Fact]
    public async Task AccountCannotBeSelectedAsItsOwnRecipient()
    {
        await using var scope = _provider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin = new IdentityUser
        {
            UserName = "admin@example.com",
            Email = "admin@example.com"
        };
        await userManager.CreateAsync(admin);
        await userManager.AddToRoleAsync(admin, "Admin");

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "admin@example.com"
        });

        var recipient = await service.ResolveAccountDeletionRecipientAsync(admin.Id);

        Assert.Null(recipient);
    }

    [Fact]
    public async Task AccountDeletionTransfersOwnerIdAndDeletesAccount()
    {
        await using var scope = _provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        var account = new IdentityUser { UserName = "account@example.com", Email = "account@example.com" };
        await userManager.CreateAsync(admin);
        await userManager.CreateAsync(account);
        await userManager.AddToRoleAsync(admin, "Admin");

        db.Expenses.AddRange(
            Expense("A", account.Id),
            Expense("B", account.Id));
        await db.SaveChangesAsync();

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>
        {
            ["InitialAdmin:Email"] = "admin@example.com"
        });
        var result = await service.TransferExpensesAndDeleteAccountAsync(account);

        Assert.True(result);
        Assert.Null(await userManager.FindByIdAsync(account.Id));
        Assert.All(await db.Expenses.ToListAsync(), expense =>
            Assert.Equal(admin.Id, expense.OwnerId));
    }

    [Fact]
    public async Task AccountDeletionWithoutValidRecipientLeavesAccountAndExpensesUnchanged()
    {
        await using var scope = _provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Admin"));

        var admin1 = new IdentityUser { UserName = "admin1@example.com", Email = "admin1@example.com" };
        var admin2 = new IdentityUser { UserName = "admin2@example.com", Email = "admin2@example.com" };
        var account = new IdentityUser { UserName = "account@example.com", Email = "account@example.com" };
        await userManager.CreateAsync(admin1);
        await userManager.CreateAsync(admin2);
        await userManager.CreateAsync(account);
        await userManager.AddToRoleAsync(admin1, "Admin");
        await userManager.AddToRoleAsync(admin2, "Admin");

        db.Expenses.Add(new Expense
        {
            Description = "Unchanged",
            Amount = 1,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = account.Id
        });
        await db.SaveChangesAsync();

        var service = CreateService(scope.ServiceProvider, new Dictionary<string, string?>());
        var result = await service.TransferExpensesAndDeleteAccountAsync(account);

        Assert.False(result);
        Assert.NotNull(await userManager.FindByIdAsync(account.Id));
        Assert.All(await db.Expenses.ToListAsync(), expense =>
            Assert.Equal(account.Id, expense.OwnerId));
    }

    private ExpenseOwnershipService CreateService(
        IServiceProvider provider,
        Dictionary<string, string?> values)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        return new ExpenseOwnershipService(
            provider.GetRequiredService<ApplicationDbContext>(),
            configuration,
            provider.GetRequiredService<ILogger<ExpenseOwnershipService>>(),
            provider.GetRequiredService<UserManager<IdentityUser>>());
    }

    private static Expense Expense(string description, string? ownerId = null)
    {
        return new Expense
        {
            Description = description,
            Amount = 1,
            Category = "Test",
            Date = DateTime.UtcNow,
            OwnerId = ownerId
        };
    }

    public void Dispose()
    {
        _provider.Dispose();
        _connection.Dispose();
    }
}
