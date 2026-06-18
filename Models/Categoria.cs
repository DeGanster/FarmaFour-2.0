using System.ComponentModel.DataAnnotations;

namespace Farmafour.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [MaxLength(200)]
    public string? Descripcion { get; set; }

    public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
}
