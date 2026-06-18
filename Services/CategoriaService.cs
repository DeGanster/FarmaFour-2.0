using Farmafour.Data;
using Farmafour.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Services;

public interface ICategoriaService
{
    Task<List<Categoria>> GetAllAsync();
    Task<Categoria?> GetByIdAsync(int id);
    Task<Categoria> CreateAsync(Categoria categoria);
    Task UpdateAsync(Categoria categoria);
    Task DeleteAsync(int id);
}

public class CategoriaService : ICategoriaService
{
    private readonly IDbContextFactory<FarmaFourContext> _contextFactory;

    public CategoriaService(IDbContextFactory<FarmaFourContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<List<Categoria>> GetAllAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Categorias.OrderBy(c => c.Nombre).ToListAsync();
    }

    public async Task<Categoria?> GetByIdAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Categorias.FindAsync(id);
    }

    public async Task<Categoria> CreateAsync(Categoria categoria)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Categorias.Add(categoria);
        await ctx.SaveChangesAsync();
        return categoria;
    }

    public async Task UpdateAsync(Categoria categoria)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Categorias.Update(categoria);
        await ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        var categoria = await ctx.Categorias.FindAsync(id);
        if (categoria != null)
        {
            ctx.Categorias.Remove(categoria);
            await ctx.SaveChangesAsync();
        }
    }
}
