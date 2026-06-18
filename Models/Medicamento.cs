using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farmafour.Models;

public class Medicamento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(200)]
    public string Nombre { get; set; } = "";

    [MaxLength(500)]
    public string? Descripcion { get; set; }

    [MaxLength(50)]
    public string? CodigoBarras { get; set; }

    [MaxLength(150)]
    public string? Laboratorio { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría")]
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public int StockActual { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo debe ser mayor o igual a 0")]
    public int StockMinimo { get; set; } = 10;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0")]
    public decimal PrecioVenta { get; set; }

    [Required(ErrorMessage = "La unidad de medida es obligatoria")]
    [MaxLength(50)]
    public string UnidadMedida { get; set; } = "Unidad";

    public bool RequiereReceta { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
