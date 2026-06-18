using Farmafour.Data;
using Farmafour.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Services;

public interface ILoteService
{
    Task<List<Lote>> GetAllWithDetailsAsync();
    Task<Lote?> GetByIdAsync(int id);
    Task<List<Lote>> GetByMedicamentoAsync(int medicamentoId);
    Task<List<Lote>> GetDisponiblesParaSalidaAsync(int medicamentoId);
    Task<List<Lote>> GetProximosAVencerAsync(int dias = 30);
    Task<List<Lote>> GetVencidosAsync();
    Task UpdateAsync(Lote lote);
    Task<int> GetTotalActivosAsync();
}

public class LoteService : ILoteService
{
    private readonly IDbContextFactory<FarmaFourContext> _contextFactory;

    public LoteService(IDbContextFactory<FarmaFourContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<List<Lote>> GetAllWithDetailsAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Lotes
            .Include(l => l.Medicamento).ThenInclude(m => m.Categoria)
            .Include(l => l.Proveedor)
            .OrderByDescending(l => l.FechaIngreso)
            .ToListAsync();
    }

    public async Task<Lote?> GetByIdAsync(int id)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Lotes
            .Include(l => l.Medicamento)
            .Include(l => l.Proveedor)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<List<Lote>> GetByMedicamentoAsync(int medicamentoId)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Lotes
            .Include(l => l.Proveedor)
            .Where(l => l.MedicamentoId == medicamentoId && l.Activo)
            .OrderBy(l => l.FechaVencimiento)
            .ToListAsync();
    }

    public async Task<List<Lote>> GetDisponiblesParaSalidaAsync(int medicamentoId)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Lotes
            .Where(l => l.MedicamentoId == medicamentoId
                     && l.Activo
                     && l.CantidadDisponible > 0
                     && l.FechaVencimiento >= DateTime.Today)
            .OrderBy(l => l.FechaVencimiento)
            .ToListAsync();
    }

    public async Task<List<Lote>> GetProximosAVencerAsync(int dias = 30)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        var limite = DateTime.Today.AddDays(dias);
        return await ctx.Lotes
            .Include(l => l.Medicamento)
            .Include(l => l.Proveedor)
            .Where(l => l.Activo && l.CantidadDisponible > 0
                     && l.FechaVencimiento >= DateTime.Today
                     && l.FechaVencimiento <= limite)
            .OrderBy(l => l.FechaVencimiento)
            .ToListAsync();
    }

    public async Task<List<Lote>> GetVencidosAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Lotes
            .Include(l => l.Medicamento)
            .Include(l => l.Proveedor)
            .Where(l => l.Activo && l.FechaVencimiento < DateTime.Today && l.CantidadDisponible > 0)
            .OrderBy(l => l.FechaVencimiento)
            .ToListAsync();
    }

    public async Task UpdateAsync(Lote lote)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        ctx.Lotes.Update(lote);
        await ctx.SaveChangesAsync();
    }

    public async Task<int> GetTotalActivosAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Lotes.CountAsync(l => l.Activo && l.CantidadDisponible > 0);
    }
}
