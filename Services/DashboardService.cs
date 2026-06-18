using Farmafour.Data;
using Farmafour.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Services;

public class DashboardStats
{
    public int TotalMedicamentos { get; set; }
    public int TotalProveedores { get; set; }
    public int TotalLotesActivos { get; set; }
    public int MovimientosHoy { get; set; }
    public int AlertasStockBajo { get; set; }
    public int AlertasVencimiento { get; set; }
    public int LotesVencidos { get; set; }
    public List<Movimiento> MovimientosRecientes { get; set; } = new();
    public List<Medicamento> MedicamentosBajoStock { get; set; } = new();
    public List<Lote> LotesProximosVencer { get; set; } = new();
}

public interface IDashboardService
{
    Task<DashboardStats> GetStatsAsync();
}

public class DashboardService : IDashboardService
{
    private readonly IDbContextFactory<FarmaFourContext> _contextFactory;

    public DashboardService(IDbContextFactory<FarmaFourContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<DashboardStats> GetStatsAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();

        var hoy = DateTime.Today;
        var en30Dias = hoy.AddDays(30);

        var stats = new DashboardStats
        {
            TotalMedicamentos = await ctx.Medicamentos.CountAsync(m => m.Activo),
            TotalProveedores = await ctx.Proveedores.CountAsync(p => p.Activo),
            TotalLotesActivos = await ctx.Lotes.CountAsync(l => l.Activo && l.CantidadDisponible > 0),
            MovimientosHoy = await ctx.Movimientos.CountAsync(m => m.Fecha.Date == hoy),
            AlertasStockBajo = await ctx.Medicamentos.CountAsync(m => m.Activo && m.StockActual <= m.StockMinimo),
            AlertasVencimiento = await ctx.Lotes.CountAsync(l => l.Activo && l.CantidadDisponible > 0
                                     && l.FechaVencimiento >= hoy && l.FechaVencimiento <= en30Dias),
            LotesVencidos = await ctx.Lotes.CountAsync(l => l.Activo && l.CantidadDisponible > 0
                                     && l.FechaVencimiento < hoy)
        };

        stats.MovimientosRecientes = await ctx.Movimientos
            .Include(m => m.Medicamento)
            .Include(m => m.Lote)
            .OrderByDescending(m => m.Fecha)
            .Take(8)
            .ToListAsync();

        stats.MedicamentosBajoStock = await ctx.Medicamentos
            .Include(m => m.Categoria)
            .Where(m => m.Activo && m.StockActual <= m.StockMinimo)
            .OrderBy(m => m.StockActual)
            .Take(5)
            .ToListAsync();

        stats.LotesProximosVencer = await ctx.Lotes
            .Include(l => l.Medicamento)
            .Where(l => l.Activo && l.CantidadDisponible > 0
                     && l.FechaVencimiento >= hoy && l.FechaVencimiento <= en30Dias)
            .OrderBy(l => l.FechaVencimiento)
            .Take(5)
            .ToListAsync();

        return stats;
    }
}
