using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.UseCases.Productos;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Infrastructure.Repositories;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
public class ProductosController(ListarProductos listar, ApplicationDbContext db, CrearProductoService crear) : Controller
{
    public async Task<IActionResult> Index(string? buscar, int pagina = 1, CancellationToken ct = default) =>
        View(ProductosListadoViewModel.Crear(await listar.Ejecutar(buscar, pagina, ct)));

    [HttpGet]
    public async Task<IActionResult> Crear(CancellationToken ct) => await Formulario(null, ct);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(string? datos, CancellationToken ct)
    {
        try
        {
            var modelo = JsonSerializer.Deserialize<ProductoCrearModel>(datos ?? "", new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (modelo is null) throw new ArgumentException("Completa los datos del producto.");
            await crear.CrearAsync(modelo, ct);
            return RedirectToAction(nameof(Index));
        }
        catch (JsonException) { ModelState.AddModelError("", "Los datos del formulario no son válidos."); }
        catch (CampoProductoException ex) { ViewBag.ErrorCampo = ex.Campo; ViewBag.ErrorMensaje = ex.Message; }
        catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
        catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo guardar el producto. Revisa los datos e inténtalo de nuevo."); }
        return await Formulario(datos, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(Guid id, CancellationToken ct)
    {
        var producto = await db.Productos.AsNoTracking().Include(x => x.Marca)
            .Include(x => x.Categorias).ThenInclude(x => x.Categoria)
            .Include(x => x.UnidadesMedida)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.Atributo)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.ValorAtributo)
            .AsSplitQuery().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (producto is null) return NotFound();
        var modelo = new ProductoCrearModel {
            Nombre = producto.Nombre, Marca = producto.Marca.Nombre,
            Categoria = producto.Categorias.OrderBy(x => x.Categoria.Nombre).Select(x => x.Categoria.Nombre).FirstOrDefault(),
            Descripcion = producto.Descripcion,
            UnidadPrincipal = producto.UnidadesMedida.FirstOrDefault(x => x.EsPrincipal)?.UnidadMedidaId ?? Guid.Empty,
            Unidades = producto.UnidadesMedida.Where(x => !x.EsPrincipal).Select(x => new UnidadCrearModel { Id = x.UnidadMedidaId, Factor = x.FactorConversion }).ToList(),
            Variantes = producto.Variantes.Select(x => new VarianteCrearModel { Id = x.Id, Precio = x.Precio, Stock = x.Stock,
                Atributos = x.Atributos.Select(a => new AtributoCrearModel { Nombre = a.Atributo.Nombre, Valor = a.ValorAtributo.Valor }).ToList() }).ToList()
        };
        ViewBag.EditarId = id;
        return await Formulario(JsonSerializer.Serialize(modelo, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }), ct);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, string? datos, CancellationToken ct)
    {
        if (!await db.Productos.AnyAsync(x => x.Id == id, ct)) return NotFound();
        try {
            var modelo = JsonSerializer.Deserialize<ProductoCrearModel>(datos ?? "", new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (modelo is null) throw new ArgumentException("Completa los datos del producto.");
            await crear.CrearAsync(modelo, ct, id);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (JsonException) { ModelState.AddModelError("", "Los datos del formulario no son válidos."); }
        catch (CampoProductoException ex) { ViewBag.ErrorCampo = ex.Campo; ViewBag.ErrorMensaje = ex.Message; }
        catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
        catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo guardar el producto. Revisa los datos e inténtalo de nuevo."); }
        ViewBag.EditarId = id;
        return await Formulario(datos, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var producto = await db.Productos.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ProductoEliminarViewModel(x.Id, x.Nombre, x.Variantes.Count, buscar, pagina))
            .SingleOrDefaultAsync(ct);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpPost, ActionName("Eliminar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEliminar(Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var producto = await db.Productos.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (producto is null) return NotFound();

        db.Productos.Remove(producto);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException)
        {
            TempData["Mensaje"] = "No se pudo eliminar el producto. Inténtalo de nuevo.";
            TempData["TipoMensaje"] = "error";
            return RedirectToAction(nameof(Eliminar), new { id, buscar, pagina });
        }

        TempData["Mensaje"] = "El producto y sus variantes se eliminaron correctamente.";
        return RedirectToAction(nameof(Index), new { buscar, pagina });
    }

    private async Task<IActionResult> Formulario(string? datos, CancellationToken ct)
    {
        ViewBag.Datos = datos ?? "";
        ViewBag.Marcas = await db.Marcas.AsNoTracking().OrderBy(x => x.Nombre).Select(x => x.Nombre).ToListAsync(ct);
        ViewBag.Categorias = await db.Categorias.AsNoTracking().OrderBy(x => x.Nombre).Select(x => x.Nombre).ToListAsync(ct);
        ViewBag.Unidades = await db.UnidadesMedida.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(ct);
        ViewBag.Atributos = await db.Atributos.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new { x.Id, x.Nombre }).ToListAsync(ct);
        ViewBag.Valores = await db.ValoresAtributo.AsNoTracking().Select(x => new { x.AtributoId, x.Valor }).ToListAsync(ct);
        return View("Crear");
    }
}
