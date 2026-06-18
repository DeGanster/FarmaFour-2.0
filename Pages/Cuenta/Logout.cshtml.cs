using Farmafour.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Farmafour.Pages.Cuenta;

[IgnoreAntiforgeryToken]
public class LogoutModel(
    SignInManager<Usuario> signInManager,
    ILogger<LogoutModel> logger) : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        await signInManager.SignOutAsync();
        logger.LogInformation("Usuario cerró sesión.");
        return Redirect("/login");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await signInManager.SignOutAsync();
        logger.LogInformation("Usuario cerró sesión.");
        return Redirect("/login");
    }
}
