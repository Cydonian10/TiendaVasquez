using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.UseCases.Usuarios;
using TiendaVasquez.Models;
using TiendaVasquez.Presentation.Mappers;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
public class UsuariosController(ListarUsuarios listar, ObtenerUsuario obtener, CrearUsuario crear, ActualizarUsuario actualizar) : Controller
{
    public async Task<IActionResult> Index(string? buscar, string? rol, int pagina = 1, CancellationToken ct = default) =>
        View(UsuarioMapper.AListado(await listar.Ejecutar(buscar, rol, pagina, ct)));

    public IActionResult Crear() => View(new UsuarioFormulario());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioFormulario model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var resultado = await crear.Ejecutar(UsuarioMapper.ADatos(model), ct);
        AgregarErrores(resultado);
        if (!ModelState.IsValid) return View(model);
        TempData["Mensaje"] = "Usuario creado correctamente.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Editar(string id, CancellationToken ct)
    {
        var usuario = await obtener.Ejecutar(id, ct);
        if (usuario is null) return NotFound();
        ViewData["UsuarioId"] = id;
        return View(UsuarioMapper.AFormulario(usuario));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(string id, UsuarioFormulario model, CancellationToken ct)
    {
        ViewData["UsuarioId"] = id;
        ModelState.Remove(nameof(model.Password));
        if (!ModelState.IsValid)
        {
            if (await obtener.Ejecutar(id, ct) is null) return NotFound();
            return View(model);
        }
        var resultado = await actualizar.Ejecutar(id, User.FindFirstValue(ClaimTypes.NameIdentifier), UsuarioMapper.ADatos(model), ct);
        if (!resultado.Encontrado) return NotFound();
        AgregarErrores(resultado);
        if (!ModelState.IsValid) return View(model);
        TempData["Mensaje"] = "Usuario actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }
    private void AgregarErrores(ResultadoUsuario resultado)
    {
        foreach (var error in resultado.Errores) ModelState.AddModelError(error.Campo, error.Mensaje);
    }
}
