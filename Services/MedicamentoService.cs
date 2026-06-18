using Farmafour.Data;
using Farmafour.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Services;

public interface IMedicamentoService
{
    Task<List<Medicamento>> GetAllWithCategoriaAsync();
    Task<Medicamento?> GetByIdAsync(int id);
    Task<Medicamento?> GetByIdWithDetailsAsync(int id);
    Task<Medicamento> CreateAsync(Medicamento medicamento);
    Task UpdateAsync(Medicamento medicamento);
    Task DeleteAsync(int id);
    Task<List<Medicamento>> GetBajoStockAsync();
    Task<int> GetTotalAsync();
}

public class MedicamentoService : IMedicamentoService
{
    private readonly IDbContextFactory<FarmaFourContext> _contextFactory;

    public MedicamentoService(IDbContextFactory<FarmaFourContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<List<Medicamento>> GetAllWithCategoriaAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Medicamentos
            .Include(m => m.Categoria)
            .OrderBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<Medicamento?> GetByIdAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Medicamentos.FindAsync(id);
    }

    public async Task<Medicamento?> GetByIdWithDetailsAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Medicamentos
            .Include(m => m.Categoria)
            .Include(m => m.Lotes.Where(l => l.Activo))
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Medicamento> CreateAsync(Medicamento medicamento)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Medicamentos.Add(medicamento);
        await ctx.SaveChangesAsync();
        return medicamento;
    }

    public async Task UpdateAsync(Medicamento medicamento)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Medicamentos.Update(medicamento);
        await ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        var medicamento = await ctx.Medicamentos.FindAsync(id);
        if (medicamento != null)
        {
            medicamento.Activo = false;
            await ctx.SaveChangesAsync();
        }
    }

    public async Task<List<Medicamento>> GetBajoStockAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Medicamentos
            .Include(m => m.Categoria)
            .Where(m => m.Activo && m.StockActual <= m.StockMinimo)
            .OrderBy(m => m.StockActual)
            .ToListAsync();
    }

    public async Task<int> GetTotalAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Medicamentos.CountAsync(m => m.Activo);
    }
}
