using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Mappers;
using TiendaVasquez.Domain.Productos;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Productos;

public class ObtenerProducto(IProductoRepository repositorio) : ICasoDeUso
{
    public async Task<DatosProductoDto?> Ejecutar(Guid id, CancellationToken ct)
    {
        var producto = await repositorio.ObtenerAsync(id, ct);
        return producto is null ? null : ProductoDtoMapper.ADatos(producto);
    }

    public Task<bool> Existe(Guid id, CancellationToken ct) => repositorio.ExisteAsync(id, ct);
}

public class ObtenerCatalogosProducto(IProductoRepository repositorio) : ICasoDeUso
{
    public Task<CatalogosProductoDto> Ejecutar(CancellationToken ct) =>
        repositorio.ObtenerCatalogosAsync(ct);
}

public class GuardarProducto(IProductoRepository repositorio, IAlertasStock alertas) : ICasoDeUso
{
    public async Task<ResultadoGuardarProductoDto> Ejecutar(Guid? id, DatosProductoDto datos, CancellationToken ct)
    {
        try
        {
            ValidacionProducto.ValidarDatos(datos);
            var resultado = await repositorio.GuardarDatosAsync(id, datos, ct);
            if (resultado.NuevosStockBajo is { Count: > 0 } variantes)
                await alertas.PublicarAsync(variantes);

            return resultado;
        }
        catch (ProductoInvalidoException ex)
        {
            return new(true, new(ex.Campo, ex.Message));
        }
    }
}

public class EliminarProducto(IProductoRepository repositorio) : ICasoDeUso
{
    public Task<ProductoParaEliminarDto?> Obtener(Guid id, CancellationToken ct) =>
        repositorio.ObtenerParaEliminarAsync(id, ct);

    public Task<ResultadoEliminarProducto> Ejecutar(Guid id, CancellationToken ct) =>
        repositorio.EliminarAsync(id, ct);
}
