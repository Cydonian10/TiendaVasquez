using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.UseCases.Ventas;
using TiendaVasquez.Presentation.Mappers;
using TiendaVasquez.Presentation.Models;
using TiendaVasquez.Presentation.Pdf;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class VentasController(ConsultarCatalogoVenta catalogo, ConsultarVentas consultar, RegistrarVenta registrar,
    TicketVentaPdf pdf) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(VentaMapper.APuntoDeVenta(await catalogo.ObtenerFiltros(ct), await consultar.Recientes(ct),
            await consultar.Clientes(ct)));

    [HttpGet]
    public async Task<IActionResult> Catalogo([FromQuery] CatalogoVentaFiltroModel filtro, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { mensaje = "Revisa los filtros del catálogo." });

        return Json(VentaMapper.ACatalogo(await catalogo.Ejecutar(VentaMapper.AFiltro(filtro), ct)));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar([FromBody] RegistrarVentaModel? modelo, CancellationToken ct)
    {
        if (!ModelState.IsValid || modelo is null || modelo.Lineas?.Any(x => x is null) == true)
            return BadRequest(new { mensaje = "Revisa los datos de la venta." });
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) is not { } usuarioId)
            return Forbid();

        var resultado = await registrar.Ejecutar(VentaMapper.AEntrada(modelo, usuarioId, User.Identity?.Name ?? usuarioId), ct);
        if (resultado.Id is { } id)
            return Json(new { ticket = Url.Action(nameof(Ticket), new { id }) });

        var error = new { mensaje = resultado.Error };
        return resultado.Conflicto ? Conflict(error) : BadRequest(error);
    }

    [HttpGet]
    public async Task<IActionResult> Historial(DateOnly? fecha, int pagina = 1, CancellationToken ct = default) =>
        View(VentaMapper.AHistorial(await consultar.Historial(fecha, pagina, ct)));

    [HttpGet]
    public async Task<IActionResult> Ticket(Guid id, CancellationToken ct)
    {
        var ticket = await consultar.Ticket(id, ct);
        return ticket is null ? NotFound() : View(VentaMapper.ATicket(ticket));
    }

    [HttpGet]
    public async Task<IActionResult> DescargarTicket(Guid id, CancellationToken ct)
    {
        var ticket = await consultar.Ticket(id, ct);
        if (ticket is null)
            return NotFound();

        var modelo = VentaMapper.ATicket(ticket);
        return File(pdf.Generar(modelo), "application/pdf", $"ticket-{modelo.Venta.Numero}.pdf");
    }
}
