namespace ExpenseTrackerApp.Models;

public class ExpenseIndexViewModel
{
    public IReadOnlyList<Expense> Expenses { get; init; } = [];

    public decimal Total { get; init; }

    public string? SelectedCategory { get; init; }

    public string? SearchTerm { get; init; }

    public string SortOrder { get; init; } = "newest";
}
