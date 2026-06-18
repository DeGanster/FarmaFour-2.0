using Farmafour.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Farmafour.Pages.Cuenta;

[IgnoreAntiforgeryToken]
public class LoginModel(
    SignInManager<Usuario> signInManager,
    ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string ReturnUrl { get; set; } = "/";

    public string? MensajeError { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
    {
        // Si ya está autenticado no tiene sentido mostrar el login
        if (signInManager.IsSignedIn(User))
            return Redirect("/");

        ReturnUrl = returnUrl ?? "/";

        // Limpiar cookies externas residuales
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";

        if (!ModelState.IsValid)
            return Page();

        var result = await signInManager.PasswordSignInAsync(
            userName: Input.Email,
            password: Input.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            logger.LogInformation("Usuario {Email} inició sesión.", Input.Email);
            var destino = Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/";
            return Redirect(destino);
        }

        MensajeError = result switch
        {
            { IsLockedOut: true }      => "Esta cuenta está bloqueada temporalmente.",
            { IsNotAllowed: true }     => "Esta cuenta no tiene permiso para iniciar sesión.",
            { RequiresTwoFactor: true } => "Se requiere autenticación de dos factores.",
            _                          => "Correo o contraseña incorrectos."
        };

        logger.LogWarning("Intento de login fallido para {Email}. Resultado: {Result}",
            Input.Email, MensajeError);

        return Page();
    }
}
