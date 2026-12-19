using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerApp.Controllers;

public sealed class AccountController(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    RoleManager<IdentityRole> roleManager,
    ExpenseOwnershipService ownershipService) : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (!await roleManager.RoleExistsAsync("User"))
            await roleManager.CreateAsync(new IdentityRole("User"));

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, LocalizeIdentityError(error));
            return View(model);
        }

        await userManager.AddToRoleAsync(user, "User");
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToLocal(returnUrl);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
            return RedirectToLocal(model.ReturnUrl);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty,
                "Llogaria është bllokuar për 15 minuta pas shumë hyrjeve të dështuara.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Email-i ose fjalëkalimi është i gabuar.");
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Delete()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var recipient = await ownershipService.ResolveAccountDeletionRecipientAsync(user.Id);
        if (recipient is null)
        {
            TempData["AccountDeleteError"] =
                "Fshirja nuk mund të kryhet sepse nuk ekziston një administrator marrës i vlefshëm.";
            return View("Delete", user);
        }

        return View("Delete", user);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var deleted = await ownershipService.TransferExpensesAndDeleteAccountAsync(user);
        if (!deleted)
        {
            TempData["AccountDeleteError"] =
                "Fshirja u refuzua. Shpenzimet dhe llogaria nuk u ndryshuan.";
            return RedirectToAction(nameof(Delete));
        }

        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Expenses");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Expenses");
    }

    private static string LocalizeIdentityError(IdentityError error)
    {
        if (error.Code.Contains("Password", StringComparison.OrdinalIgnoreCase))
            return "Fjalëkalimi nuk plotëson politikat e kërkuara.";
        if (error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
            return "Ekziston tashmë një llogari me këtë email.";
        return "Regjistrimi dështoi. Kontrollo të dhënat dhe provo sërish.";
    }
}
