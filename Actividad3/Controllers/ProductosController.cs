using Actividad3.Data;
using Actividad3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Actividad3.Controllers;

public class ProductosController : Controller
{
    private readonly TienditaContext _context;
    public ProductosController(TienditaContext context)
    {
        _context = context;
    }

    // GET: /Productos
    // Async: libera el hilo del servidor mientras SQL Server responde.
    // AsNoTracking: consulta de solo lectura, no necesitamos que EF vigile los cambios.
    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .AsNoTracking()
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
