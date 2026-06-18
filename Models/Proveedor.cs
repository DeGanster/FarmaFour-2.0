using System.ComponentModel.DataAnnotations;

namespace Farmafour.Models;

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(150)]
    public string Nombre { get; set; } = "";

    [MaxLength(20)]
    public string? RUC { get; set; }

    [MaxLength(100)]
    public string? Contacto { get; set; }

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [MaxLength(100)]
    [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
    public string? Email { get; set; }

    [MaxLength(200)]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
}
