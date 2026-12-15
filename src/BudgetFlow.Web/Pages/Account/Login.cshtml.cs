using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Account;

public class LoginModel(
    SignInManager<IdentityUser<Guid>> signIn) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    public string EnteredUsername { get; private set; } = "";
    public bool HasCredentialFailure { get; private set; }

    public async Task<IActionResult> OnPostAsync(
        string? username, string? password)
    {
        EnteredUsername = username is { Length: <= 128 } ? username : "";

        if (string.IsNullOrWhiteSpace(username))
            ModelState.AddModelError("username", T("Auth.UsernameRequired"));
        else if (username.Length > 30)
            ModelState.AddModelError("username", T("Auth.UsernameFormat"));

        if (string.IsNullOrEmpty(password))
            ModelState.AddModelError("password", T("Auth.PasswordRequired"));
        else if (password.Length > 128)
            ModelState.AddModelError("password", T("Auth.PasswordTooLong"));

        if (!ModelState.IsValid)
            return Page();

        var result = await signIn.PasswordSignInAsync(
            username!, password!, isPersistent: false, lockoutOnFailure: true);

        if (result.Succeeded)
            return RedirectToPage("/Index");

        // Never distinguish unknown username, wrong password, or account lockout.
        HasCredentialFailure = true;
        ModelState.AddModelError("",
            T("Anmeldung nicht möglich. Prüfen Sie Ihre Angaben oder versuchen Sie es später erneut."));

        return Page();
    }
}
