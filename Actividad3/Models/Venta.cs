using Actividad3.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Actividad3.Models;

public class Venta
{
    public int Id { get; set; }

    [Required]
    public int ProductoId { get; set; }

    public int? ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public DateTime FechaVenta { get; set; } = DateTime.UtcNow;

    public Producto? Producto { get; set; }
    public Cliente? Cliente { get; set; }
}