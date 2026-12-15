using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Account;

public class RegisterModel(
    UserManager<IdentityUser<Guid>> users,
    IConfiguration configuration) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    public string EnteredUsername { get; private set; } = "";

    public async Task<IActionResult> OnPostAsync(
        string? username,
        string? password,
        string? confirmation,
        string? invitation)
    {
        EnteredUsername = username is { Length: <= 128 } ? username : "";

        if (string.IsNullOrWhiteSpace(username))
            ModelState.AddModelError("username", T("Auth.UsernameRequired"));
        else if (!Regex.IsMatch(username, @"\A[a-zA-Z0-9._-]{3,30}\z"))
            ModelState.AddModelError("username", T("Auth.UsernameFormat"));

        if (string.IsNullOrEmpty(password))
            ModelState.AddModelError("password", T("Auth.PasswordRequired"));
        else if (password.Length is < 12 or > 128)
            ModelState.AddModelError("password", T("Auth.PasswordLength"));
        else if (!password.Any(c => c is >= 'A' and <= 'Z') ||
                 !password.Any(c => c is >= 'a' and <= 'z') ||
                 !password.Any(c => c is >= '0' and <= '9') ||
                 !password.Any(c => !(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9')))
            ModelState.AddModelError("password", T("Auth.PasswordPolicy"));

        if (string.IsNullOrEmpty(confirmation))
            ModelState.AddModelError("confirmation", T("Auth.ConfirmationRequired"));
        else if (password != confirmation)
            ModelState.AddModelError("confirmation", T("Auth.PasswordMismatch"));

        var expected = configuration["BudgetFlow:InvitationCode"];
        if (string.IsNullOrEmpty(invitation))
            ModelState.AddModelError("invitation", T("Auth.InvitationRequired"));
        else if (invitation.Length > 128 || string.IsNullOrEmpty(expected) ||
                 !CryptographicOperations.FixedTimeEquals(
                     Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(invitation)))
            ModelState.AddModelError("invitation", T("Auth.InvitationInvalid"));

        // All independent field errors are collected before any account-store operation.
        if (!ModelState.IsValid)
            return Page();

        var user = new IdentityUser<Guid>
        {
            Id = Guid.NewGuid(),
            UserName = username!,
            LockoutEnabled = true
        };

        var result = await users.CreateAsync(user, password!);

        if (!result.Succeeded)
        {
            if (result.Errors.Any() && result.Errors.All(error => error.Code == "DuplicateUserName"))
                ModelState.AddModelError("username", T("Auth.UsernameUnavailable"));
            else
                ModelState.AddModelError("", T("Registrierung nicht möglich. Prüfen Sie Ihre Angaben."));
            return Page();
        }

        var registrationDate = await users.AddClaimAsync(
            user,
            new Claim(
                "budgetflow:registered_at",
                DateTime.UtcNow.ToString(
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture)));

        if (!registrationDate.Succeeded)
        {
            HttpContext.RequestServices
                .GetRequiredService<ILogger<RegisterModel>>()
                .LogWarning(
                    "Registration date could not be recorded.");
        }

        TempData["Auth.RegistrationSuccess"] = true;
        return RedirectToPage("/Account/Login");
    }
}
