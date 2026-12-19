using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerApp.Models;

public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Email është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Email nuk është i vlefshëm.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [DataType(DataType.Password)]
    [StringLength(128, MinimumLength = 12, ErrorMessage = "Fjalëkalimi duhet të ketë së paku 12 karaktere.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Fjalëkalimet nuk përputhen.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Email është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Email nuk është i vlefshëm.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Më mbaj të identifikuar")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
