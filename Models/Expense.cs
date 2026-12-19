using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTrackerApp.Models;

public class Expense
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Përshkrimi është i detyrueshëm.")]
    [StringLength(150, ErrorMessage = "Përshkrimi nuk mund të jetë më i gjatë se 150 karaktere.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Shuma është e detyrueshme.")]
    [Range(1e-28, double.MaxValue,
        ErrorMessage = "Shuma duhet të jetë më e madhe se zero.")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Kategoria është e detyrueshme.")]
    [StringLength(50, ErrorMessage = "Kategoria nuk mund të jetë më e gjatë se 50 karaktere.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data është e detyrueshme.")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }

    public string? OwnerId { get; set; }

    public IdentityUser? Owner { get; set; }
}
