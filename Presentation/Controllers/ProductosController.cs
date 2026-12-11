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
