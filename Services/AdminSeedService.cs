using ExpenseTrackerApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ExpenseTrackerApp.Services;

public sealed class AdminSeedService
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminSeedService> _logger;
    private readonly IdentityOptions _identityOptions;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminSeedService(
        ApplicationDbContext dbContext,
        IConfiguration configuration,
        ILogger<AdminSeedService> logger,
        IOptions<IdentityOptions> identityOptions,
        RoleManager<IdentityRole> roleManager,
        UserManager<IdentityUser> userManager)
    {
        _dbContext = dbContext;
        _configuration = configuration;
        _logger = logger;
        _identityOptions = identityOptions.Value;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IdentityUser?> SeedAsync(CancellationToken cancellationToken = default)
    {
        var email = _configuration["InitialAdmin:Email"]?.Trim();
        var password = _configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning(
                "Konfigurimi i administratorit fillestar mungon. Administratori nuk u krijua.");
            return null;
        }

        if (!IsValidEmail(email))
        {
            _logger.LogWarning(
                "Konfigurimi i administratorit fillestar ka email të pavlefshëm. Administratori nuk u krijua.");
            return null;
        }

        if (!IsPasswordValid(password))
        {
            _logger.LogWarning(
                "Passwordi i administratorit fillestar nuk plotëson politikën e password-it. Administratori nuk u krijua.");
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();

        await EnsureRoleAsync(AdminRole, cancellationToken);
        await EnsureRoleAsync(UserRole, cancellationToken);

        var existingAdmins = await _userManager.GetUsersInRoleAsync(AdminRole);
        if (existingAdmins.Count > 0)
        {
            _logger.LogInformation(
                "Një administrator ekziston. Seed-i nuk krijoi administrator të dytë.");
            var existingConfiguredAdmin = existingAdmins.FirstOrDefault(admin =>
                string.Equals(admin.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase));
            return existingConfiguredAdmin;
        }

        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            _logger.LogWarning(
                "Email-i i administratorit fillestar i përket një llogarie ekzistuese. Llogaria nuk u promovua në Admin.");
            return null;
        }

        var admin = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(admin, password);
        if (!createResult.Succeeded)
        {
            _logger.LogWarning(
                "Krijimi i administratorit fillestar dështoi. Gabimet e Password/Identity nuk përmbajnë vlerën e password-it.");
            return null;
        }

        var roleResult = await _userManager.AddToRoleAsync(admin, AdminRole);
        if (roleResult.Succeeded)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(
                "Administratori fillestar u krijua nga konfigurimi i sigurt.");
            return admin;
        }

        await _userManager.DeleteAsync(admin);
        _logger.LogWarning(
            "Caktimi i rolit Admin dështoi. Llogaria e krijuar u fshi për të shmangur gjendjen të pjesshme.");
        return null;
    }

    public bool IsPasswordValid(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        var passwordOptions = _identityOptions.Password;
        if (password.Length < Math.Max(12, passwordOptions.RequiredLength))
        {
            return false;
        }

        if (passwordOptions.RequireDigit && !password.Any(char.IsDigit))
        {
            return false;
        }

        if (passwordOptions.RequireUppercase && !password.Any(char.IsUpper))
        {
            return false;
        }

        if (passwordOptions.RequireLowercase && !password.Any(char.IsLower))
        {
            return false;
        }

        if (passwordOptions.RequireNonAlphanumeric && !password.Any(character => !char.IsLetterOrDigit(character)))
        {
            return false;
        }

        var uniqueCharacters = password.Distinct().Count();
        if (uniqueCharacters < Math.Max(1, passwordOptions.RequiredUniqueChars))
        {
            return false;
        }

        return true;
    }

    private async Task EnsureRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new System.Net.Mail.MailAddress(email);
            return string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
