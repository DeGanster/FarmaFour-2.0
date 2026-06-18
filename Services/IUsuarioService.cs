using Farmafour.Models;
using Microsoft.AspNetCore.Identity;

namespace Farmafour.Services;

public record UsuarioDto(string Id, string Email, string Nombre, string Rol);

public interface IUsuarioService
{
    Task<List<UsuarioDto>> GetUsuariosAsync();
    Task<IdentityResult> CrearUsuarioAsync(string email, string nombre, string password, string rol);
    Task<IdentityResult> EliminarUsuarioAsync(string id);
    Task<IdentityResult> CambiarRolAsync(string userId, string rolActual, string nuevoRol);
    Task<IdentityResult> ResetearPasswordAsync(string userId, string nuevaPassword);
}
