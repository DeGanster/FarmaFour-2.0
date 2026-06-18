using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farmafour.Models;

public class Lote
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El número de lote es obligatorio")]
    [MaxLength(100)]
    public string NumeroLote { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un medicamento")]
    public int MedicamentoId { get; set; }
    public Medicamento Medicamento { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor")]
    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;

    public DateTime FechaFabricacion { get; set; } = DateTime.Today;
    public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddYears(2);

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad inicial debe ser mayor a 0")]
    public int CantidadInicial { get; set; }

    public int CantidadDisponible { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "El precio de compra debe ser mayor o igual a 0")]
    public decimal PrecioCompra { get; set; }

    public DateTime FechaIngreso { get; set; } = DateTime.Now;
    public bool Activo { get; set; } = true;

    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
