using Farmafour.Data;
using Farmafour.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Services;

public interface IProveedorService
{
    Task<List<Proveedor>> GetAllAsync();
    Task<Proveedor?> GetByIdAsync(int id);
    Task<Proveedor> CreateAsync(Proveedor proveedor);
    Task UpdateAsync(Proveedor proveedor);
    Task DeleteAsync(int id);
    Task<int> GetTotalAsync();
}

public class ProveedorService : IProveedorService
{
    private readonly IDbContextFactory<FarmaFourContext> _contextFactory;

    public ProveedorService(IDbContextFactory<FarmaFourContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<List<Proveedor>> GetAllAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Proveedores.OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<Proveedor?> GetByIdAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Proveedores.FindAsync(id);
    }

    public async Task<Proveedor> CreateAsync(Proveedor proveedor)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Proveedores.Add(proveedor);
        await ctx.SaveChangesAsync();
        return proveedor;
    }

    public async Task UpdateAsync(Proveedor proveedor)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Proveedores.Update(proveedor);
        await ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        var proveedor = await ctx.Proveedores.FindAsync(id);
        if (proveedor != null)
        {
            proveedor.Activo = false;
            await ctx.SaveChangesAsync();
        }
    }

    public async Task<int> GetTotalAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Proveedores.CountAsync(p => p.Activo);
    }
}
