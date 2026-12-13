using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.UseCases.Tareas;
using TiendaVasquez.Presentation.Mappers;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Controllers;

[Authorize(Roles = "ADMIN")]
public class TareasController(
    ListarTareas listar,
    ObtenerTarea obtener,
    CrearTarea crear,
    ActualizarTarea actualizar,
    EliminarTarea eliminar,
    IValidator<TareaFormulario> validator
) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await listar.Ejecutar(ct));

    public async Task<IActionResult> Detalles(Guid id, CancellationToken ct)
    {
        var tarea = await obtener.Ejecutar(id, ct);
        return tarea is null ? NotFound() : View(tarea);
    }

    public IActionResult Crear() => View(new TareaFormulario());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(TareaFormulario formulario, CancellationToken ct)
    {
        await Validar(formulario, ct);
        if (!ModelState.IsValid)
            return View(formulario);
        await crear.Ejecutar(TareaMapper.AEntidad(formulario), ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(Guid id, CancellationToken ct)
    {
        var tarea = await obtener.Ejecutar(id, ct);
        if (tarea is null)
            return NotFound();
        ViewData["TareaId"] = id;
        return View(TareaMapper.AFormulario(tarea));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        Guid id,
        TareaFormulario formulario,
        CancellationToken ct
    )
    {
        await Validar(formulario, ct);
        if (!ModelState.IsValid)
        {
            if (await obtener.Ejecutar(id, ct) is null)
                return NotFound();
            ViewData["TareaId"] = id;
            return View(formulario);
        }
        return await actualizar.Ejecutar(TareaMapper.AEntidad(formulario, id), ct)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        var tarea = await obtener.Ejecutar(id, ct);
        return tarea is null ? NotFound() : View(tarea);
    }

    [HttpPost, ActionName("Eliminar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEliminar(Guid id, CancellationToken ct) =>
        await eliminar.Ejecutar(id, ct) ? RedirectToAction(nameof(Index)) : NotFound();

    private async Task Validar(TareaFormulario formulario, CancellationToken ct)
    {
        var resultado = await validator.ValidateAsync(formulario, ct);
        foreach (var error in resultado.Errors)
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
    }
}
