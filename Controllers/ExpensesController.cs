using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ExpenseTrackerApp.Controllers;

public class ExpensesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(
        string? selectedCategory,
        string? searchTerm,
        string? sortOrder,
        DateTime? dateFrom,
        DateTime? dateTo)
    {
        var query = context.Expenses.AsNoTracking().AsQueryable();

        if (dateFrom.HasValue)
        {
            var startDate = dateFrom.Value.Date;
            query = query.Where(expense => expense.Date >= startDate);
        }

        if (dateTo.HasValue && dateTo.Value.Date < DateTime.MaxValue.Date)
        {
            var endDateExclusive = dateTo.Value.Date.AddDays(1);
            query = query.Where(expense => expense.Date < endDateExclusive);
        }

        if (!string.IsNullOrWhiteSpace(selectedCategory))
        {
            query = query.Where(expense => expense.Category == selectedCategory);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();
            var escapedSearchTerm = searchTerm
                .Replace("~", "~~")
                .Replace("%", "~%")
                .Replace("_", "~_");
            var pattern = $"%{escapedSearchTerm}%";
            query = query.Where(expense => EF.Functions.Like(expense.Description, pattern, "~"));
        }

        var normalizedSortOrder = string.Equals(sortOrder, "oldest", StringComparison.OrdinalIgnoreCase)
            ? "oldest"
            : "newest";

        var orderedQuery = normalizedSortOrder == "oldest"
            ? query.OrderBy(expense => expense.Date).ThenBy(expense => expense.Id)
            : query.OrderByDescending(expense => expense.Date).ThenByDescending(expense => expense.Id);

        var expenses = await orderedQuery.ToListAsync();

        return View(new ExpenseIndexViewModel
        {
            Expenses = expenses,
            Total = expenses.Sum(expense => expense.Amount),
            SelectedCategory = selectedCategory,
            SearchTerm = searchTerm,
            DateFrom = dateFrom?.Date,
            DateTo = dateTo?.Date,
            SortOrder = normalizedSortOrder
        });
    }

    [HttpGet]
    [Authorize]
    public IActionResult Create()
    {
        return View(new Expense { Date = DateTime.Today });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Description,Amount,Category,Date")] Expense expense)
    {
        if (!ModelState.IsValid)
        {
            return View(expense);
        }

        expense.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        context.Expenses.Add(expense);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var expense = await context.Expenses.FindAsync(id);
        if (expense is null)
            return NotFound();
        if (!CanManageExpense(expense))
            return Forbid();
        return View(expense);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Description,Amount,Category,Date")] Expense expense)
    {
        if (id != expense.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(expense);
        }

        var existingExpense = await context.Expenses.FindAsync(id);
        if (existingExpense is null)
        {
            return NotFound();
        }
        if (!CanManageExpense(existingExpense))
            return Forbid();

        existingExpense.Description = expense.Description;
        existingExpense.Amount = expense.Amount;
        existingExpense.Category = expense.Category;
        existingExpense.Date = expense.Date;

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var expense = await context.Expenses
            .FirstOrDefaultAsync(item => item.Id == id);

        if (expense is null)
            return NotFound();
        if (!CanManageExpense(expense))
            return Forbid();
        return View(expense);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var expense = await context.Expenses.FindAsync(id);
        if (expense is null)
        {
            return NotFound();
        }
        if (!CanManageExpense(expense))
            return Forbid();

        context.Expenses.Remove(expense);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CanManageExpense(Expense expense)
    {
        if (User.IsInRole("Admin"))
            return true;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrEmpty(userId) &&
               string.Equals(expense.OwnerId, userId, StringComparison.Ordinal);
    }
}
