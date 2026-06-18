using Farmafour.Data;
using Farmafour.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Services;

public interface IMovimientoService
{
    Task<List<Movimiento>> GetAllWithDetailsAsync();
    Task<List<Movimiento>> GetRecentesAsync(int cantidad = 10);
    Task<int> GetMovimientosHoyAsync();
    Task RegistrarEntradaAsync(Lote lote, string observacion = "");
    Task<(bool exito, string mensaje)> RegistrarSalidaAsync(int loteId, int cantidad, string observacion = "");
}

public class MovimientoService : IMovimientoService
{
    private readonly IDbContextFactory<FarmaFourContext> _contextFactory;

    public MovimientoService(IDbContextFactory<FarmaFourContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<List<Movimiento>> GetAllWithDetailsAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Movimientos
            .Include(m => m.Medicamento)
            .Include(m => m.Lote)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }

    public async Task<List<Movimiento>> GetRecentesAsync(int cantidad = 10)
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Movimientos
            .Include(m => m.Medicamento)
            .Include(m => m.Lote)
            .OrderByDescending(m => m.Fecha)
            .Take(cantidad)
            .ToListAsync();
    }

    public async Task<int> GetMovimientosHoyAsync()
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();
        return await ctx.Movimientos.CountAsync(m => m.Fecha.Date == DateTime.Today);
    }

    public async Task RegistrarEntradaAsync(Lote lote, string observacion = "")
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();

        lote.CantidadDisponible = lote.CantidadInicial;
        lote.FechaIngreso = DateTime.Now;
        ctx.Lotes.Add(lote);
        await ctx.SaveChangesAsync();

        var medicamento = await ctx.Medicamentos.FindAsync(lote.MedicamentoId);
        if (medicamento != null)
            medicamento.StockActual += lote.CantidadInicial;

        ctx.Movimientos.Add(new Movimiento
        {
            Tipo = TipoMovimiento.Entrada,
            MedicamentoId = lote.MedicamentoId,
            LoteId = lote.Id,
            Cantidad = lote.CantidadInicial,
            Fecha = DateTime.Now,
            Observacion = string.IsNullOrEmpty(observacion) ? $"Entrada de lote {lote.NumeroLote}" : observacion,
            PrecioUnitario = lote.PrecioCompra
        });

        await ctx.SaveChangesAsync();
    }

    public async Task<(bool exito, string mensaje)> RegistrarSalidaAsync(
        int loteId, int cantidad, string observacion = "")
    {
        await using var ctx = await _contextFactory.CreateDbContextAsync();

        var lote = await ctx.Lotes
            .Include(l => l.Medicamento)
            .FirstOrDefaultAsync(l => l.Id == loteId);

        if (lote == null)
            return (false, "El lote seleccionado no fue encontrado.");

        if (lote.FechaVencimiento < DateTime.Today)
            return (false, $"El lote {lote.NumeroLote} está vencido y no puede despacharse.");

        if (lote.CantidadDisponible < cantidad)
            return (false, $"Stock insuficiente en el lote {lote.NumeroLote}. Disponible: {lote.CantidadDisponible}.");

        lote.CantidadDisponible -= cantidad;
        lote.Medicamento.StockActual -= cantidad;

        ctx.Movimientos.Add(new Movimiento
        {
            Tipo = TipoMovimiento.Salida,
            MedicamentoId = lote.MedicamentoId,
            LoteId = loteId,
            Cantidad = cantidad,
            Fecha = DateTime.Now,
            Observacion = string.IsNullOrEmpty(observacion) ? "Despacho de medicamento" : observacion,
            PrecioUnitario = lote.Medicamento.PrecioVenta
        });

        await ctx.SaveChangesAsync();
        return (true, "Salida registrada exitosamente.");
    }
}
