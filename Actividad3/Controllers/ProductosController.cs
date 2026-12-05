using Actividad3.Data;
using Actividad3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Actividad3.Controllers;

public class ProductosController : Controller
{
    private readonly TienditaContext _context;

    // DIP: el contexto llega por constructor; el controlador no sabe cómo se crea ni qué proveedor usa.
    // Eso permite cambiarlo o testear con un doble sin tocar esta clase.
    public ProductosController(TienditaContext context) => _context = context;

    // GET: /Productos
    // Include trae la categoría en la misma consulta; AsNoTracking evita que EF siga entidades de solo lectura.
    // async/await mantiene libre el hilo del servidor mientras responde SQL Server.
    public async Task<IActionResult> Index() =>
        View(await _context.Productos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .ToListAsync());

    // GET: /promociones-del-mes/barrio-norte
    // Ruta SEO-friendly: una URL legible y con palabras clave ("promociones",
    // "barrio-norte") frente a la ruta convencional /Productos/OfertasEspeciales.
    // Los buscadores indexan mejor el texto de la URL y el usuario entiende el
    // contenido antes de hacer clic; ademas el atributo [Route] desacopla la
    // direccion publica del nombre interno de la accion, permitiendo cambiarla
    // sin romper enlaces ni el resto del codigo.
    [Route("promociones-del-mes/barrio-norte")]
    public async Task<IActionResult> OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";

        // Productos relevantes para la promocion: con stock disponible,
        // ordenados por precio (los mas convenientes primero).
        // AsNoTracking porque solo se muestra informacion y async/await libera
        // el hilo del servidor mientras SQL Server responde.
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .Where(p => p.Stock > 0)
            .OrderBy(p => p.Precio)
            .ToListAsync();

        return View(productos);
    }

    // GET: /Productos/Create
    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View();
    }

    // POST: /Productos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(producto.CategoriaId);
            return View(producto);
        }

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Productos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // AsNoTracking porque este GET solo muestra datos; el POST es quien actualiza.
        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        await CargarCategoriasAsync(producto.CategoriaId);
        return View(producto);
    }

    // POST: /Productos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Producto producto)
    {
        if (id != producto.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(producto.CategoriaId);
            return View(producto);
        }

        try
        {
            _context.Update(producto);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ProductoExisteAsync(producto.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Productos/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        return View(producto);
    }

    // POST: /Productos/Delete/5
    // Se usa DeleteConfirmed con ActionName("Delete") por la sobrecarga de nombres de acción.
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto is null)
        {
            return NotFound();
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategoriasAsync(int? categoriaSeleccionada = null)
    {
        var categorias = await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", categoriaSeleccionada);
    }

    private Task<bool> ProductoExisteAsync(int id)
    {
        return _context.Productos.AnyAsync(p => p.Id == id);
    }
}
