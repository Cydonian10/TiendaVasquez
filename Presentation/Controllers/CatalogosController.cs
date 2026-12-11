using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("catalogos/{tipo}")]
public class CatalogosController(ApplicationDbContext db) : Controller
{
    private static string? Titulo(string tipo) => tipo switch { "marcas" => "Marcas", "categorias" => "Categorías", "unidades" => "Unidades de medida", _ => null };
    private IQueryable<CatalogoElemento> Consulta(string tipo) => tipo switch
    {
        "marcas" => db.Marcas.Select(x => new CatalogoElemento { Id = x.Id, Nombre = x.Nombre }),
        "categorias" => db.Categorias.Select(x => new CatalogoElemento { Id = x.Id, Nombre = x.Nombre }),
        _ => db.UnidadesMedida.Select(x => new CatalogoElemento { Id = x.Id, Nombre = x.Nombre, Abreviacion = x.Abreviacion })
    };

    private const int TamanoPagina = 10;

    [HttpGet("")]
    public async Task<IActionResult> Index(string tipo, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var titulo = Titulo(tipo);
        if (titulo is null) return NotFound();
        buscar = string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim();
        var consulta = Consulta(tipo).AsNoTracking();
        if (buscar is not null)
        {
            var termino = buscar.ToLowerInvariant();
            consulta = consulta.Where(x => x.Nombre.ToLower().Contains(termino));
        }
        var total = await consulta.CountAsync(ct);
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);
        var elementos = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip((pagina - 1) * TamanoPagina).Take(TamanoPagina).ToListAsync(ct);
        return View(new CatalogoListado(tipo, titulo, elementos, pagina, totalPaginas, total, buscar));
    }

    [HttpGet("crear")]
    public IActionResult Crear(string tipo, string? buscar, int pagina = 1) => Formulario(tipo, new CatalogoFormulario { Pagina = pagina, Buscar = buscar });

    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(string tipo, Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        if (Titulo(tipo) is null) return NotFound();
        var item = await Consulta(tipo).AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        return item is null ? NotFound() : Formulario(tipo, new CatalogoFormulario { Id = item.Id, Nombre = item.Nombre, Abreviacion = item.Abreviacion, Pagina = pagina, Buscar = buscar });
    }

    [HttpPost("guardar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(string tipo, CatalogoFormulario modelo, CancellationToken ct)
    {
        if (Titulo(tipo) is null) return NotFound();
        modelo.Nombre = modelo.Nombre?.Trim();
        modelo.Abreviacion = modelo.Abreviacion?.Trim();
        if (tipo == "unidades" && string.IsNullOrWhiteSpace(modelo.Abreviacion))
            ModelState.AddModelError(nameof(modelo.Abreviacion), "Ingresa una abreviación.");
        if (string.IsNullOrWhiteSpace(modelo.Nombre)) ModelState.AddModelError(nameof(modelo.Nombre), "Ingresa un nombre.");
        if (modelo.Id.HasValue && !await Consulta(tipo).AnyAsync(x => x.Id == modelo.Id.Value, ct)) return NotFound();
        if (!string.IsNullOrWhiteSpace(modelo.Nombre) && await Consulta(tipo).AnyAsync(x => x.Id != modelo.Id && x.Nombre.ToLower() == modelo.Nombre.ToLower(), ct))
            ModelState.AddModelError(nameof(modelo.Nombre), "Ya existe un registro con este nombre.");
        if (!ModelState.IsValid) return Formulario(tipo, modelo);
        if (modelo.Id is Guid id)
        {
            switch (tipo)
            {
                case "marcas": (await db.Marcas.SingleAsync(x => x.Id == id, ct)).Nombre = modelo.Nombre!; break;
                case "categorias": (await db.Categorias.SingleAsync(x => x.Id == id, ct)).Nombre = modelo.Nombre!; break;
                case "unidades":
                    var unidad = await db.UnidadesMedida.SingleAsync(x => x.Id == id, ct);
                    unidad.Nombre = modelo.Nombre!;
                    unidad.Abreviacion = modelo.Abreviacion;
                    break;
            }
        }
        else
        {
            switch (tipo)
            {
                case "marcas": db.Marcas.Add(new Marca { Nombre = modelo.Nombre! }); break;
                case "categorias": db.Categorias.Add(new Categoria { Nombre = modelo.Nombre! }); break;
                case "unidades": db.UnidadesMedida.Add(new UnidadMedida { Nombre = modelo.Nombre!, Abreviacion = modelo.Abreviacion }); break;
            }
        }
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo guardar. Inténtalo nuevamente."); return Formulario(tipo, modelo); }
        TempData["Mensaje"] = "Registro guardado correctamente.";
        return RedirectToAction(nameof(Index), new { tipo, pagina = modelo.Pagina, buscar = modelo.Buscar });
    }

    [HttpPost("eliminar/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(string tipo, Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        if (Titulo(tipo) is null) return NotFound();
        object? entidad = tipo switch
        {
            "marcas" => await db.Marcas.FindAsync([id], ct),
            "categorias" => await db.Categorias.FindAsync([id], ct),
            _ => await db.UnidadesMedida.FindAsync([id], ct)
        };
        if (entidad is null) return NotFound();
        bool enUso = tipo switch
        {
            "marcas" => await db.Productos.AnyAsync(x => x.MarcaId == id, ct),
            "categorias" => await db.ProductoCategorias.AnyAsync(x => x.CategoriaId == id, ct),
            _ => await db.ProductoUnidadesMedida.AnyAsync(x => x.UnidadMedidaId == id, ct)
        };
        if (enUso) { TempData["Mensaje"] = "No se puede eliminar: el registro está asociado a productos."; TempData["TipoMensaje"] = "error"; return RedirectToAction(nameof(Index), new { tipo, pagina, buscar }); }
        db.Remove(entidad);
        try { await db.SaveChangesAsync(ct); TempData["Mensaje"] = "Registro eliminado correctamente."; }
        catch (DbUpdateException) { TempData["Mensaje"] = "No se pudo eliminar el registro. Verifica si está en uso."; TempData["TipoMensaje"] = "error"; }
        return RedirectToAction(nameof(Index), new { tipo, pagina, buscar });
    }

    private IActionResult Formulario(string tipo, CatalogoFormulario modelo)
    {
        var titulo = Titulo(tipo);
        if (titulo is null) return NotFound();
        ViewBag.Tipo = tipo;
        ViewBag.TituloCatalogo = titulo;
        return View("Formulario", modelo);
    }
}
