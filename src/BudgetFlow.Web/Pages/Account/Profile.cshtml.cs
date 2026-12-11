using BudgetFlow.Web.Services;
using System.Text.Json;
using BudgetFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Account;

[RequestSizeLimit(3 * 1024 * 1024)]
public class ProfileModel(
    UserManager<IdentityUser<Guid>> users,
    SignInManager<IdentityUser<Guid>> signIn) : PageModel
{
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

        var environment = HttpContext.RequestServices
            .GetRequiredService<IWebHostEnvironment>();

        var content = await ProfilePhotoStore.ReadAsync(
            environment, user.Id, HttpContext.RequestAborted);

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
                "Bitte wähle ein gültiges Profilbild aus.");

            return Page();
        }

        var environment = HttpContext.RequestServices
            .GetRequiredService<IWebHostEnvironment>();

        try
        {
            await ProfilePhotoStore.SaveAsync(
                environment, user.Id, photo,
                HttpContext.RequestAborted);
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException
                or ArgumentException)
        {
            HttpContext.RequestServices
                .GetRequiredService<ILogger<ProfileModel>>()
                .LogWarning(ex, "Profile photo upload failed.");

            ModelState.AddModelError("",
                "Das Profilbild konnte nicht gespeichert werden.");

            return Page();
        }

        SuccessMessage = "Dein Profilbild wurde gespeichert.";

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

        var environment = HttpContext.RequestServices
            .GetRequiredService<IWebHostEnvironment>();

        try
        {
            ProfilePhotoStore.Remove(environment, user.Id);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException)
        {
            ModelState.AddModelError("",
                "Das Profilbild konnte nicht entfernt werden.");

            return Page();
        }

        SuccessMessage = "Dein Profilbild wurde entfernt.";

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
                "Bitte bestätige die Kontolöschung vollständig.");

            return Page();
        }

        if (await users.IsLockedOutAsync(user))
        {
            ModelState.AddModelError("",
                "Bitte versuche es später erneut.");

            return Page();
        }

        if (!await users.CheckPasswordAsync(user, deletePassword))
        {
            await users.AccessFailedAsync(user);

            ModelState.AddModelError("",
                "Das aktuelle Passwort ist nicht korrekt.");

            return Page();
        }

        var environment = HttpContext.RequestServices
            .GetRequiredService<IWebHostEnvironment>();

        var database = HttpContext.RequestServices
            .GetRequiredService<BudgetFlowDbContext>();

        var path = Path.GetFullPath(Path.Combine(
            environment.ContentRootPath,
            "App_Data", "users",
            user.Id.ToString("N") + ".db"));

        var actualPath = Path.GetFullPath(
            database.Database.GetDbConnection().DataSource);

        if (!string.Equals(path, actualPath,
            StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Unexpected personal database path.");
        }

        await database.Database.CloseConnectionAsync();

        var result = await users.DeleteAsync(user);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                "Das Konto konnte nicht gelöscht werden.");

            return Page();
        }

        bool filesRemoved = true;

        foreach (var suffix in new[] {
            "", "-wal", "-shm", "-journal"
        })
        {
            try
            {
                System.IO.File.Delete(path + suffix);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException)
            {
                filesRemoved = false;

                HttpContext.RequestServices
                    .GetRequiredService<ILogger<ProfileModel>>()
                    .LogError(ex,
                        "Account {AccountId}: database cleanup failed.",
                        user.Id);
            }
        }

        try
        {
            ProfilePhotoStore.Remove(environment, user.Id);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException)
        {
            filesRemoved = false;

            HttpContext.RequestServices
                .GetRequiredService<ILogger<ProfileModel>>()
                .LogError(ex,
                    "Account {AccountId}: photo cleanup failed.",
                    user.Id);
        }

        await signIn.SignOutAsync();

        TempData["AccountDeletionNotice"] = filesRemoved
            ? "Dein Konto und die zugehörigen Daten wurden gelöscht."
            : "Dein Konto wurde gelöscht. Die vollständige Entfernung "
              + "der gespeicherten Daten erfordert administrative Unterstützung.";

        return RedirectToPage("/Account/Login");
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        if (await users.GetUserAsync(User) is null)
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Account/Login");
        }

        var database = HttpContext.RequestServices
            .GetRequiredService<BudgetFlowDbContext>();

        var tables = new[]
        {
            "Categories",
            "Transactions",
            "Budgets",
            "SavingsGoals",
            "SavingsContributions"
        };

        var records = new Dictionary<string, object>();

        await database.Database.OpenConnectionAsync();

        try
        {
            var connection = database.Database.GetDbConnection();

            await using var transaction =
                await connection.BeginTransactionAsync();

            foreach (var table in tables)
            {
                var rows =
                    new List<Dictionary<string, object?>>();

                await using var command =
                    connection.CreateCommand();

                command.Transaction = transaction;
                command.CommandText =
                    $"SELECT * FROM {table} ORDER BY Id";

                await using var reader =
                    await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var row =
                        new Dictionary<string, object?>();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] =
                            reader.IsDBNull(i)
                                ? null
                                : reader.GetValue(i);
                    }

                    rows.Add(row);
                }

                records[table] = rows;
            }

            await transaction.CommitAsync();
        }
        finally
        {
            await database.Database.CloseConnectionAsync();
        }

        var export = new
        {
            application = "BudgetFlow",
            formatVersion = 1,
            exportedAt = DateTimeOffset.UtcNow,
            currency = "EUR",
            moneyUnit = "cent",
            data = records
        };

        var content = JsonSerializer.SerializeToUtf8Bytes(
            export,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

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
                "Bitte gib einen gültigen Anzeigenamen ein "
                + "(maximal 50 Zeichen).");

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
                "Der Anzeigename konnte nicht gespeichert werden.");

            return Page();
        }

        await signIn.RefreshSignInAsync(user);

        SuccessMessage = "Dein Anzeigename wurde gespeichert.";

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
                "Bitte überprüfen Sie Ihre Passworteingaben.");

            return Page();
        }

        var result = await users.ChangePasswordAsync(
            user, currentPassword, newPassword);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                "Das Passwort konnte nicht geändert werden. "
                + "Prüfen Sie das aktuelle Passwort und die "
                + "Passwortanforderungen.");

            return Page();
        }

        await signIn.RefreshSignInAsync(user);

        SuccessMessage = "Dein Passwort wurde erfolgreich geändert.";

        return RedirectToPage();
    }
}
