using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Domain.UseCases.Usuarios;
using TiendaVasquez.Models;
using TiendaVasquez.Presentation.Mappers;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
public class UsuariosController(
    ListarUsuarios listar,
    ObtenerUsuario obtener,
    CrearUsuario crear,
    ActualizarUsuario actualizar,
    CambiarEstadoUsuario cambiarEstado
) : Controller
{
    public async Task<IActionResult> Index(
        string? buscar,
        string? rol,
        int pagina = 1,
        CancellationToken ct = default
    ) => View(UsuarioMapper.AListado(await listar.Ejecutar(buscar, rol, pagina, ct)));

    public IActionResult Crear() => View(new UsuarioFormulario());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioFormulario model, CancellationToken ct)
    {
        CorregirFechaInvalida();
        if (!ModelState.IsValid)
            return View(model);
        var resultado = await crear.Ejecutar(UsuarioMapper.ADatos(model), ct);
        AgregarErrores(resultado);
        if (!ModelState.IsValid)
            return View(model);
        TempData["Mensaje"] = "Usuario creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(string id, CancellationToken ct)
    {
        var usuario = await obtener.Ejecutar(id, ct);
        if (usuario is null)
            return NotFound();
        ViewData["UsuarioId"] = id;
        return View(UsuarioMapper.AFormulario(usuario));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        string id,
        UsuarioFormulario model,
        CancellationToken ct
    )
    {
        ViewData["UsuarioId"] = id;
        ModelState.Remove(nameof(model.Password));
        CorregirFechaInvalida();
        if (!ModelState.IsValid)
        {
            if (await obtener.Ejecutar(id, ct) is null)
                return NotFound();
            return View(model);
        }
        var resultado = await actualizar.Ejecutar(
            id,
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            UsuarioMapper.ADatos(model),
            ct
        );
        if (!resultado.Encontrado)
            return NotFound();
        AgregarErrores(resultado);
        if (!ModelState.IsValid)
            return View(model);
        TempData["Mensaje"] = "Usuario actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(
        string id,
        bool activo,
        string? buscar,
        string? rol,
        int pagina,
        CancellationToken ct
    )
    {
        var resultado = await cambiarEstado.Ejecutar(
            id,
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            activo,
            ct
        );
        if (!resultado.Encontrado)
            return NotFound();
        TempData["Mensaje"] =
            resultado.Errores.Count > 0 ? resultado.Errores[0].Mensaje
            : activo ? "Usuario activado correctamente."
            : "Usuario desactivado correctamente.";
        if (resultado.Errores.Count > 0)
            TempData["TipoMensaje"] = "error";
        return RedirectToAction(
            nameof(Index),
            new
            {
                buscar,
                rol,
                pagina,
            }
        );
    }

    private void CorregirFechaInvalida()
    {
        var campo = nameof(UsuarioFormulario.FechaNacimiento);
        if (
            ModelState.TryGetValue(campo, out var estado)
            && estado.Errors.Any(e => e.Exception is not null)
        )
        {
            estado.Errors.Clear();
            estado.Errors.Add("Selecciona una fecha de nacimiento válida.");
        }
    }

    private void AgregarErrores(ResultadoUsuarioDto resultado)
    {
        foreach (var error in resultado.Errores)
            ModelState.AddModelError(error.Campo, error.Mensaje);
    }
}
