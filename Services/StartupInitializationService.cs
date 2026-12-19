namespace ExpenseTrackerApp.Services;

public sealed class StartupInitializationService
{
    private readonly AdminSeedService _adminSeedService;
    private readonly ExpenseOwnershipService _ownershipService;

    public StartupInitializationService(
        AdminSeedService adminSeedService,
        ExpenseOwnershipService ownershipService)
    {
        _adminSeedService = adminSeedService;
        _ownershipService = ownershipService;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var initialAdmin = await _adminSeedService.SeedAsync(cancellationToken);
        if (initialAdmin is null)
        {
            return;
        }

        await _ownershipService.TransferNullOwnerExpensesAfterSeedAsync(
            initialAdmin,
            cancellationToken);
    }
}
