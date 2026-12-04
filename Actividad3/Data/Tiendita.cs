using Actividad3.Models;
using Microsoft.EntityFrameworkCore;

namespace Actividad3.Data;

public class TienditaContext : DbContext
{
    public TienditaContext(DbContextOptions<TienditaContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
}