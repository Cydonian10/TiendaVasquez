using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.UseCases.Productos;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
public class ProductosController(ListarProductos listar) : Controller
{
    public async Task<IActionResult> Index(string? buscar, int pagina = 1, CancellationToken ct = default) =>
        View(ProductosListadoViewModel.Crear(await listar.Ejecutar(buscar, pagina, ct)));
}
