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

    public async Task<IActionResult> OnPostAsync(
        string? username,
        string? password,
        string? confirmation,
        string? invitation)
    {
        var expected = configuration["BudgetFlow:InvitationCode"];

        if (string.IsNullOrEmpty(expected) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(invitation ?? "")))
        {
            ModelState.AddModelError("", T("Ungültiger Einladungscode."));
            return Page();
        }

        if (username is null ||
            !Regex.IsMatch(username, @"^[a-zA-Z0-9._-]{3,30}$") ||
            password is null ||
            password.Length is < 12 or > 128 ||
            password != confirmation)
        {
            ModelState.AddModelError("",
                T("Bitte überprüfen Sie Benutzername und Passwort."));
            return Page();
        }

        var user = new IdentityUser<Guid>
        {
            Id = Guid.NewGuid(),
            UserName = username,
            LockoutEnabled = true
        };

        var result = await users.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                T("Registrierung nicht möglich. Prüfen Sie Ihre Angaben."));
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

        return RedirectToPage("/Account/Login");
    }
}
