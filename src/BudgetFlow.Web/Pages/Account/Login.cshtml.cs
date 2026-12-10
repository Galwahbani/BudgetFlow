using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Account;

public class LoginModel(
    SignInManager<IdentityUser<Guid>> signIn) : PageModel
{
    public async Task<IActionResult> OnPostAsync(
        string? username, string? password)
    {
        if (username is not null &&
            username.Length <= 30 &&
            password is not null &&
            password.Length <= 128)
        {
            var result = await signIn.PasswordSignInAsync(
                username, password,
                isPersistent: false,
                lockoutOnFailure: true);

            if (result.Succeeded)
                return RedirectToPage("/Index");
        }

        ModelState.AddModelError("",
            "Anmeldung nicht möglich. Prüfen Sie Ihre Angaben oder versuchen Sie es später erneut.");

        return Page();
    }
}
