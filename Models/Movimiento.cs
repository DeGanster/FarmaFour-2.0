using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farmafour.Models;

public enum TipoMovimiento
{
    Entrada = 1,
    Salida = 2
}

public class Movimiento
{
    public int Id { get; set; }

    public TipoMovimiento Tipo { get; set; }

    public int MedicamentoId { get; set; }
    public Medicamento Medicamento { get; set; } = null!;

    public int LoteId { get; set; }
    public Lote Lote { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int Cantidad { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;

    [MaxLength(300)]
    public string? Observacion { get; set; }

    [MaxLength(100)]
    public string UsuarioRegistro { get; set; } = "Sistema";

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioUnitario { get; set; }
}
