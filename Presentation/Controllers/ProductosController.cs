using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.UseCases.Productos;
using TiendaVasquez.Presentation.Mappers;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
public class ProductosController(
    ListarProductos listar,
    ObtenerProducto obtener,
    ObtenerCatalogosProducto catalogos,
    GuardarProducto guardar,
    EliminarProducto eliminar
) : Controller
{
    private static readonly JsonSerializerOptions JsonFormulario = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task<IActionResult> Index(string? buscar, int pagina = 1, CancellationToken ct = default) =>
        View(ProductoMapper.AListado(await listar.Ejecutar(buscar, pagina, ct)));

    [HttpGet]
    public Task<IActionResult> Crear(CancellationToken ct) => Formulario(null, null, null, ct);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Crear(string? datos, CancellationToken ct) => Guardar(null, datos, ct);

    [HttpGet]
    public async Task<IActionResult> Editar(Guid id, CancellationToken ct)
    {
        var producto = await obtener.Ejecutar(id, ct);
        if (producto is null)
            return NotFound();

        var datos = JsonSerializer.Serialize(ProductoMapper.AModelo(producto), JsonFormulario);
        return await Formulario(id, datos, null, ct);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, string? datos, CancellationToken ct)
    {
        if (!await obtener.Existe(id, ct))
            return NotFound();

        return await Guardar(id, datos, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var producto = await eliminar.Obtener(id, ct);
        return producto is null ? NotFound() : View(ProductoMapper.AConfirmacion(producto, buscar, pagina));
    }

    [HttpPost, ActionName("Eliminar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEliminar(Guid id, string? buscar, int pagina = 1, CancellationToken ct = default)
    {
        var resultado = await eliminar.Ejecutar(id, ct);
        if (resultado == ResultadoEliminarProducto.NoEncontrado)
            return NotFound();

        if (resultado == ResultadoEliminarProducto.Error)
        {
            TempData["Mensaje"] = "No se pudo eliminar el producto. Inténtalo de nuevo.";
            TempData["TipoMensaje"] = "error";
            return RedirectToAction(nameof(Eliminar), new { id, buscar, pagina });
        }

        TempData["Mensaje"] = "El producto y sus variantes se eliminaron correctamente.";
        return RedirectToAction(nameof(Index), new { buscar, pagina });
    }

    private async Task<IActionResult> Guardar(Guid? id, string? datos, CancellationToken ct)
    {
        ProductoCrearModel? modelo;
        try
        {
            modelo = JsonSerializer.Deserialize<ProductoCrearModel>(datos ?? "", JsonFormulario);
        }
        catch (JsonException)
        {
            ModelState.AddModelError("", "Los datos del formulario no son válidos.");
            return await Formulario(id, datos, null, ct);
        }

        if (modelo is null)
        {
            ModelState.AddModelError("", "Completa los datos del producto.");
            return await Formulario(id, datos, null, ct);
        }

        DatosProductoDto entrada;
        try
        {
            entrada = ProductoMapper.ADatos(modelo);
        }
        catch (JsonException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return await Formulario(id, datos, null, ct);
        }

        var resultado = await guardar.Ejecutar(id, entrada, ct);
        if (!resultado.Encontrado)
            return NotFound();
        if (resultado.Error is not { } error)
            return RedirectToAction(nameof(Index));

        if (string.IsNullOrEmpty(error.Campo))
        {
            ModelState.AddModelError("", error.Mensaje);
            return await Formulario(id, datos, null, ct);
        }

        return await Formulario(id, datos, error, ct);
    }

    private async Task<IActionResult> Formulario(Guid? id, string? datos, ErrorProductoDto? error, CancellationToken ct) =>
        View("Crear", ProductoMapper.AFormulario(await catalogos.Ejecutar(ct), id, datos, error));
}
