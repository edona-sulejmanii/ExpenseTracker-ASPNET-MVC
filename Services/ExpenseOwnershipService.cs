using ExpenseTrackerApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApp.Services;

public sealed class ExpenseOwnershipService
{
    public const string AdminRole = "Admin";

    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ExpenseOwnershipService> _logger;
    private readonly UserManager<IdentityUser> _userManager;

    public ExpenseOwnershipService(
        ApplicationDbContext dbContext,
        IConfiguration configuration,
        ILogger<ExpenseOwnershipService> logger,
        UserManager<IdentityUser> userManager)
    {
        _dbContext = dbContext;
        _configuration = configuration;
        _logger = logger;
        _userManager = userManager;
    }

    public async Task<IdentityUser?> TransferNullOwnerExpensesAfterSeedAsync(
        IdentityUser? initialAdmin,
        CancellationToken cancellationToken = default)
    {
        if (initialAdmin is null)
        {
            return null;
        }

        if (!await _userManager.IsInRoleAsync(initialAdmin, AdminRole))
        {
            _logger.LogWarning(
                "Transferimi i shpenzimeve pa pronar u refuzua: llogaria e seed-it nuk ka rolin Admin.");
            return null;
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var nullOwnerExpenses = await _dbContext.Expenses
                .Where(expense => expense.OwnerId == null)
                .ToListAsync(cancellationToken);

            foreach (var expense in nullOwnerExpenses)
            {
                expense.OwnerId = initialAdmin.Id;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return initialAdmin;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogWarning(
                "Transferimi i shpenzimeve pa pronar dështoi dhe u anulua.");
            throw;
        }
    }

    public async Task<IdentityUser?> ResolveAccountDeletionRecipientAsync(
        string? accountUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accountUserId))
        {
            return null;
        }

        var accountUser = await _userManager.FindByIdAsync(accountUserId);
        if (accountUser is null)
        {
            return null;
        }

        if (await _userManager.IsInRoleAsync(accountUser, AdminRole))
        {
            var activeAdmins = await _userManager.GetUsersInRoleAsync(AdminRole);
            if (activeAdmins.Count == 1 &&
                activeAdmins[0].Id == accountUser.Id)
            {
                return null;
            }
        }

        var configuredEmail = _configuration["InitialAdmin:Email"]?.Trim();
        var admins = await _userManager.GetUsersInRoleAsync(AdminRole);

        if (!string.IsNullOrWhiteSpace(configuredEmail))
        {
            var matchingAdmin = admins.FirstOrDefault(admin =>
                admin.Id != accountUser.Id &&
                string.Equals(admin.Email?.Trim(), configuredEmail, StringComparison.OrdinalIgnoreCase));
            return matchingAdmin;
        }

        return admins.Count == 1 ? admins[0] : null;
    }

    public async Task<bool> TransferExpensesAndDeleteAccountAsync(
        IdentityUser accountUser,
        CancellationToken cancellationToken = default)
    {
        var recipient = await ResolveAccountDeletionRecipientAsync(accountUser.Id, cancellationToken);
        if (recipient is null)
        {
            _logger.LogWarning(
                "Fshirja e llogarisë u refuzua sepse nuk ekziston marrës i vlefshëm.");
            return false;
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var expenses = await _dbContext.Expenses
                .Where(expense => expense.OwnerId == accountUser.Id)
                .ToListAsync(cancellationToken);

            foreach (var expense in expenses)
            {
                expense.OwnerId = recipient.Id;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var deleteResult = await _userManager.DeleteAsync(accountUser);
            if (!deleteResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogWarning(
                    "Fshirja e llogarisë dështoi; transferimi dhe çdo ndryshim u anulua.");
                return false;
            }

            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogWarning(
                "Transferimi/ fshirja e llogarisë dështoi dhe i gjithë transaksioni u anulua.");
            throw;
        }
    }
}
