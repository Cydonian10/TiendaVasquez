using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.DTOs.Categorias;
using TiendaVasquez.Domain.UseCases.Categorias;
using TiendaVasquez.Presentation.Models;
using TiendaVasquez.Presentation.Mappers;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("catalogos/categorias")]
public class CategoriasController(ListarCategorias listar, ObtenerCategoria obtener, GuardarCategoria guardar, EliminarCategoria eliminar) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var resultado = await listar.Ejecutar(buscar, pagina, ct);
        return View(CategoriaMapper.AListado(resultado));
    }
    [HttpGet("crear")]
    public IActionResult Crear(string? buscar, int pagina = 1) => Formulario(new CatalogoFormulario { Pagina = pagina, Buscar = buscar });
    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var item = await obtener.Ejecutar(id, ct);
        return item is null ? NotFound() : Formulario(CategoriaMapper.AFormulario(item, pagina, buscar));
    }
    [HttpPost("guardar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(CatalogoFormulario modelo, CancellationToken ct)
    {
        if (!ModelState.IsValid) return Formulario(modelo);
        try
        {
            var resultado = await guardar.Ejecutar(modelo.Id, modelo.Nombre, modelo.Abreviacion, ct);
            if (!resultado.Encontrado) return NotFound();
            foreach (var error in resultado.Errores) ModelState.AddModelError(error.Campo, error.Mensaje);
            if (!ModelState.IsValid) return Formulario(modelo);
        }
        catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo guardar. Inténtalo nuevamente."); return Formulario(modelo); }
        TempData["Mensaje"] = "Registro guardado correctamente.";
        return RedirectToAction(nameof(Index), new { pagina = modelo.Pagina, buscar = modelo.Buscar });
    }
    [HttpPost("eliminar/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var resultado = await eliminar.Ejecutar(id, ct);
        if (resultado == ResultadoEliminacionCategoria.NoEncontrado) return NotFound();
        if (resultado == ResultadoEliminacionCategoria.Eliminado) TempData["Mensaje"] = "Registro eliminado correctamente.";
        else { TempData["Mensaje"] = resultado == ResultadoEliminacionCategoria.EnUso ? "No se puede eliminar: el registro está asociado a productos." : "No se pudo eliminar el registro. Verifica si está en uso."; TempData["TipoMensaje"] = "error"; }
        return RedirectToAction(nameof(Index), new { pagina, buscar });
    }
    private IActionResult Formulario(CatalogoFormulario modelo)
    {
        ViewBag.Tipo = "categorias";
        ViewBag.TituloCatalogo = "Categorías";
        return View("Formulario", modelo);
    }
}
