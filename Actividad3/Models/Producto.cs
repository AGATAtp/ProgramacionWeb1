using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Actividad3.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor a cero")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [DataType(DataType.Date)]
    public DateTime? FechaVencimiento { get; set; }

    public Categoria? Categoria { get; set; }
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}