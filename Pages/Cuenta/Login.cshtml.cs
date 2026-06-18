using Farmafour.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Farmafour.Pages.Cuenta;

[IgnoreAntiforgeryToken]
public class LoginModel(SignInManager<Usuario> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public string? Error { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";

        if (!ModelState.IsValid) return Page();

        var result = await signInManager.PasswordSignInAsync(
            Input.Email, Input.Password, isPersistent: false, lockoutOnFailure: false);

        if (result.Succeeded)
            return LocalRedirect(ReturnUrl);

        // Mensaje de error detallado para diagnóstico
        if (result.IsLockedOut)
            Error = "La cuenta está bloqueada temporalmente.";
        else if (result.IsNotAllowed)
            Error = "Esta cuenta no tiene permiso para iniciar sesión.";
        else if (result.RequiresTwoFactor)
            Error = "Se requiere autenticación de dos factores.";
        else
            Error = "Correo o contraseña incorrectos.";

        return Page();
    }
}
