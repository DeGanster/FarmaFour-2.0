using Microsoft.AspNetCore.Identity;

namespace Farmafour.Models;

public class Usuario : IdentityUser
{
    /// <summary>Nombre completo del usuario para mostrar en la UI.</summary>
    public string Nombre { get; set; } = string.Empty;
}
