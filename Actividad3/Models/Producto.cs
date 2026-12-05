using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Actividad3.Models;

// SRP: Producto solo representa la entidad y sus reglas de validación.
// Persistencia: TienditaContext. Cálculo de totales/ventas: Venta o un servicio aparte.
public class Producto
{
    public int Id { get; set; }

    // FK obligatoria: un producto sin categoría no debería persistirse.
    [Required]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    // Precisión en el mapeo; rango válido como regla de negocio.
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor a cero")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [DataType(DataType.Date)]
    public DateTime? FechaVencimiento { get; set; }

    // Navegación usada por EF para las relaciones; acá no hay consultas ni lógica de ventas.
    public Categoria? Categoria { get; set; }
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}