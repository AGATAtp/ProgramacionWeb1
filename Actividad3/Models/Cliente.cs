using System.ComponentModel.DataAnnotations;

namespace Actividad3.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio")]
    [StringLength(120)]
    public string NombreCompleto { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Documento { get; set; }

    [StringLength(25)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Correo no válido")]
    [StringLength(120)]
    public string? Correo { get; set; }

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}