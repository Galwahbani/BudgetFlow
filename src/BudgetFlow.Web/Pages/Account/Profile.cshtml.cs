using BudgetFlow.Application;
using BudgetFlow.Web.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace BudgetFlow.Web.Pages.Account;

[RequestSizeLimit(3 * 1024 * 1024)]
public class ProfileModel(
    UserManager<IdentityUser<Guid>> users,
    SignInManager<IdentityUser<Guid>> signIn,
    IAccountDeletionService accountDeletion,
    IFinancialExport financialExport,
    ProfilePhotoStore photos,
    IStringLocalizer<SharedResource> text,
    ILogger<ProfileModel> logger) : PageModel
{
    private string T(string key) => text[key].Value;

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (await users.GetUserAsync(User) is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        return Page();
    }

    public async Task<IActionResult> OnGetPhotoAsync()
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
            return Unauthorized();

        var content = await photos.ReadAsync(user.Id, HttpContext.RequestAborted);

        if (content is null)
            return NotFound();

        Response.Headers.CacheControl = "private, no-store";
        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(content, "image/jpeg");
    }

    public async Task<IActionResult> OnPostUploadPhotoAsync(
        IFormFile? photo)
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        if (photo is null || !ModelState.IsValid)
        {
            ModelState.AddModelError("",
                T("Bitte wähle ein gültiges Profilbild aus."));

            return Page();
        }

        try
        {
            await photos.SaveAsync(user.Id, photo, HttpContext.RequestAborted);
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError("", T(ex.Message));
            return Page();
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException
                or ArgumentException)
        {
            logger.LogWarning("Profile photo upload failed.");

            ModelState.AddModelError("",
                T("Das Profilbild konnte nicht gespeichert werden."));

            return Page();
        }

        SuccessMessage = T("Dein Profilbild wurde gespeichert.");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemovePhotoAsync()
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        try
        {
            photos.Remove(user.Id);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException)
        {
            ModelState.AddModelError("",
                T("Das Profilbild konnte nicht entfernt werden."));

            return Page();
        }

        SuccessMessage = T("Dein Profilbild wurde entfernt.");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAccountAsync(
        string? deletePassword,
        string? deleteConfirmation)
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        if (deleteConfirmation != "LÖSCHEN" ||
            string.IsNullOrEmpty(deletePassword) ||
            deletePassword.Length > 128 ||
            !ModelState.IsValid)
        {
            ModelState.AddModelError("",
                T("Bitte bestätige die Kontolöschung vollständig."));

            return Page();
        }

        if (await users.IsLockedOutAsync(user))
        {
            ModelState.AddModelError("",
                T("Bitte versuche es später erneut."));

            return Page();
        }

        if (!await users.CheckPasswordAsync(user, deletePassword))
        {
            await users.AccessFailedAsync(user);

            ModelState.AddModelError("",
                T("Das aktuelle Passwort ist nicht korrekt."));

            return Page();
        }

        var result = await accountDeletion.DeleteAsync(user.Id);
        if (result == AccountDeletionResult.Failed)
        {
            ModelState.AddModelError("",
                T("Das Konto konnte nicht gelöscht werden."));

            return Page();
        }

        await signIn.SignOutAsync();

        TempData["AccountDeletionNotice"] = result == AccountDeletionResult.Completed
            ? T("Dein Konto und die zugehörigen Daten wurden gelöscht.")
            : T("Account.CleanupPending");

        return RedirectToPage("/Account/Login");
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        var content = await financialExport.ExportAsync(
            user.Id, HttpContext.RequestAborted);

        Response.Headers.CacheControl = "no-store";

        return File(
            content,
            "application/json",
            $"BudgetFlow-Export-{DateTime.UtcNow:yyyy-MM-dd}.json");
    }

    public async Task<IActionResult> OnPostDisplayNameAsync(
        string? displayName)
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        displayName = displayName?.Trim();

        if (string.IsNullOrWhiteSpace(displayName) ||
            displayName.Length > 50 ||
            displayName.Any(c => char.IsControl(c) ||
                char.GetUnicodeCategory(c) ==
                System.Globalization.UnicodeCategory.Format))
        {
            ModelState.AddModelError("",
                T("Bitte gib einen gültigen Anzeigenamen ein "
                + "(maximal 50 Zeichen)."));

            return Page();
        }

        var claims = await users.GetClaimsAsync(user);

        var existing = claims.FirstOrDefault(
            c => c.Type == "budgetflow:display_name");

        var updated = new Claim(
            "budgetflow:display_name", displayName);

        var result = existing is null
            ? await users.AddClaimAsync(user, updated)
            : await users.ReplaceClaimAsync(
                user, existing, updated);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                T("Der Anzeigename konnte nicht gespeichert werden."));

            return Page();
        }

        await signIn.RefreshSignInAsync(user);

        SuccessMessage = T("Dein Anzeigename wurde gespeichert.");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostChangePasswordAsync(
        string? currentPassword,
        string? newPassword,
        string? confirmation)
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        if (string.IsNullOrEmpty(currentPassword) ||
            currentPassword.Length > 128 ||
            newPassword is null ||
            newPassword.Length is < 12 or > 128 ||
            newPassword != confirmation ||
            currentPassword == newPassword)
        {
            ModelState.AddModelError("",
                T("Bitte überprüfen Sie Ihre Passworteingaben."));

            return Page();
        }

        var result = await users.ChangePasswordAsync(
            user, currentPassword, newPassword);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                T("Das Passwort konnte nicht geändert werden. "
                + "Prüfen Sie das aktuelle Passwort und die "
                + "Passwortanforderungen."));

            return Page();
        }

        await signIn.RefreshSignInAsync(user);

        SuccessMessage = T("Dein Passwort wurde erfolgreich geändert.");

        return RedirectToPage();
    }
}
