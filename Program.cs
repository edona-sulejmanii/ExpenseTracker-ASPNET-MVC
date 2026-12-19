using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Services;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ExpenseTracker")
    ?? throw new InvalidOperationException("Nuk u gjet lidhja me bazën e të dhënave.");

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredUniqueChars = 1;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddAntiforgery();
builder.Services.AddScoped<AdminSeedService>();
builder.Services.AddScoped<ExpenseOwnershipService>();
builder.Services.AddScoped<StartupInitializationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var connection = dbContext.Database.GetDbConnection();
    await connection.OpenAsync();

    try
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM sqlite_master
            WHERE type = 'table' AND name = 'Expenses';
            """;
        var expensesTableExists = Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;

        await using var historyCommand = connection.CreateCommand();
        historyCommand.CommandText = """
            SELECT COUNT(*) FROM sqlite_master
            WHERE type = 'table' AND name = '__EFMigrationsHistory';
            """;
        var migrationHistoryExists = Convert.ToInt32(await historyCommand.ExecuteScalarAsync()) == 1;

        if (expensesTableExists && !migrationHistoryExists)
        {
            var isVerifiedLegacySchema =
                await LegacySqliteSchemaVerifier.IsVerifiedAsync((SqliteConnection)connection);

            if (!isVerifiedLegacySchema)
            {
                throw new InvalidOperationException(
                    "Schema SQLite e vjetër nuk është e njohur. Migrimi u ndal për të shmangur humbjen e të dhënave.");
            }

            await using var transaction = await connection.BeginTransactionAsync();

            await using var historyCreate = connection.CreateCommand();
            historyCreate.Transaction = transaction;
            historyCreate.CommandText = """
                CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                    "ProductVersion" TEXT NOT NULL
                );
                """;
            await historyCreate.ExecuteNonQueryAsync();

            await using var historyInsert = connection.CreateCommand();
            historyInsert.Transaction = transaction;
            historyInsert.CommandText = """
                INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
                VALUES ($migrationId, $productVersion);
                """;
            var migrationId = historyInsert.CreateParameter();
            migrationId.ParameterName = "$migrationId";
            migrationId.Value = "20261219183910_InitialExpenseSchema";
            historyInsert.Parameters.Add(migrationId);
            var productVersion = historyInsert.CreateParameter();
            productVersion.ParameterName = "$productVersion";
            productVersion.Value = "10.0.16";
            historyInsert.Parameters.Add(productVersion);
            await historyInsert.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        else if (!expensesTableExists && migrationHistoryExists)
        {
            throw new InvalidOperationException(
                "Migrimi u ndal: historiku EF ekziston, por tabela Expenses mungon. Verifiko schema-në para migrimit.");
        }

        dbContext.Database.Migrate();

        var startupInitialization =
            scope.ServiceProvider.GetRequiredService<StartupInitializationService>();
        await startupInitialization.InitializeAsync();
    }
    finally
    {
        await connection.CloseAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
