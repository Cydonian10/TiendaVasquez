using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.UseCases;
using TiendaVasquez.Presentation.Mappers;

namespace TiendaVasquez.Controllers;

[AllowAnonymous]
public class TiendaController(ConsultarTienda consultar) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(TiendaMapper.APortada(await consultar.Ejecutar(ct)));
}
