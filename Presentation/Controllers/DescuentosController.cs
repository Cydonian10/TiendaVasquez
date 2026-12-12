using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.UseCases.Productos;
using TiendaVasquez.Domain.UseCases.Ventas;
using TiendaVasquez.Presentation.Mappers;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class DescuentosController(ListarProductos listar, ConfigurarDescuentoVenta descuentos) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, int pagina = 1, CancellationToken ct = default) =>
        View(ProductoMapper.AListado(await listar.Ejecutar(buscar, pagina, ct)));

    [HttpGet]
    public async Task<IActionResult> Editar(Guid id, CancellationToken ct)
    {
        var producto = await descuentos.Obtener(id, ct);
        return producto is null ? NotFound() : View(VentaMapper.AEditarDescuento(producto));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar([FromRoute] Guid id, [Bind(Prefix = "Configuracion")] ConfiguracionDescuentoModel modelo,
        CancellationToken ct)
    {
        var producto = await descuentos.Obtener(id, ct);
        if (producto is null)
            return NotFound();

        if (ModelState.IsValid)
        {
            var errores = await descuentos.Guardar(id, VentaMapper.AConfiguracionEntrada(modelo), ct);
            if (errores is null)
                return NotFound();

            foreach (var (campo, mensaje) in errores)
                ModelState.AddModelError($"Configuracion.{campo}", mensaje);
        }

        if (!ModelState.IsValid)
            return View(VentaMapper.AEditarDescuento(producto, modelo));

        TempData["Mensaje"] = "Descuento por volumen guardado.";
        return RedirectToAction(nameof(Editar), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar([FromRoute] Guid id, CancellationToken ct)
    {
        if (!await descuentos.Desactivar(id, ct))
            return NotFound();

        TempData["Mensaje"] = "Descuento por volumen desactivado.";
        return RedirectToAction(nameof(Editar), new { id });
    }
}
