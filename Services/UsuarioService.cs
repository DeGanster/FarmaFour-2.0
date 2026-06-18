using Farmafour.Models;
using Microsoft.AspNetCore.Identity;

namespace Farmafour.Services;

public class UsuarioService(UserManager<Usuario> userManager) : IUsuarioService
{
    public async Task<List<UsuarioDto>> GetUsuariosAsync()
    {
        var usuarios = userManager.Users.ToList();
        var resultado = new List<UsuarioDto>();

        foreach (var u in usuarios)
        {
            var roles = await userManager.GetRolesAsync(u);
            resultado.Add(new UsuarioDto(u.Id, u.Email ?? "", u.Nombre, roles.FirstOrDefault() ?? "Sin rol"));
        }

        return resultado;
    }

    public async Task<IdentityResult> CrearUsuarioAsync(string email, string nombre, string password, string rol)
    {
        var usuario = new Usuario
        {
            UserName = email,
            Email = email,
            Nombre = nombre,
            EmailConfirmed = true   // Sin esto SignInManager rechaza el login
        };
        var result = await userManager.CreateAsync(usuario, password);
        if (!result.Succeeded) return result;

        return await userManager.AddToRoleAsync(usuario, rol);
    }

    public async Task<IdentityResult> EliminarUsuarioAsync(string id)
    {
        var usuario = await userManager.FindByIdAsync(id);
        if (usuario is null)
            return IdentityResult.Failed(new IdentityError { Description = "Usuario no encontrado." });

        return await userManager.DeleteAsync(usuario);
    }

    public async Task<IdentityResult> CambiarRolAsync(string userId, string rolActual, string nuevoRol)
    {
        var usuario = await userManager.FindByIdAsync(userId);
        if (usuario is null)
            return IdentityResult.Failed(new IdentityError { Description = "Usuario no encontrado." });

        if (!string.IsNullOrEmpty(rolActual))
            await userManager.RemoveFromRoleAsync(usuario, rolActual);

        return await userManager.AddToRoleAsync(usuario, nuevoRol);
    }

    public async Task<IdentityResult> ResetearPasswordAsync(string userId, string nuevaPassword)
    {
        var usuario = await userManager.FindByIdAsync(userId);
        if (usuario is null)
            return IdentityResult.Failed(new IdentityError { Description = "Usuario no encontrado." });

        var token = await userManager.GeneratePasswordResetTokenAsync(usuario);
        return await userManager.ResetPasswordAsync(usuario, token, nuevaPassword);
    }
}
