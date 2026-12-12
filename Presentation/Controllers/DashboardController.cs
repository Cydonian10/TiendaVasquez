using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.UseCases.Administracion;
using TiendaVasquez.Presentation.Mappers;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class DashboardController(ConsultarDashboard consultar) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? periodo, CancellationToken ct)
    {
        var seleccionado = periodo switch
        {
            "mes" => PeriodoDashboard.Mes,
            "anio" => PeriodoDashboard.Anio,
            _ => PeriodoDashboard.Semana,
        };
        return View(DashboardMapper.AVista(await consultar.Ejecutar(seleccionado, ct)));
    }

    [HttpGet]
    public async Task<IActionResult> StockBajo(CancellationToken ct) =>
        PartialView("_StockBajo", DashboardMapper.AStockBajo(await consultar.StockBajo(ct)));
}
