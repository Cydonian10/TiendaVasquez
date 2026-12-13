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

public class GuardarProducto(
    IProductoRepository repositorio, IAlertasStock alertas, IAlmacenImagenes almacen) : ICasoDeUso
{
    public async Task<ResultadoGuardarProductoDto> Ejecutar(
        Guid? id, DatosProductoDto datos, ImagenesProductoDto imagenes, CancellationToken ct)
    {
        var intentos = new List<string>();
        var descartar = true;
        ResultadoGuardarProductoDto resultado;
        try
        {
            ValidacionProducto.ValidarDatos(datos);
            await ValidacionImagenProducto.ValidarAsync(imagenes, ct);
            var imagenPrincipal = await SubirAsync(imagenes.Producto, "imagen", intentos, ct);
            var variantes = datos.Variantes.ToArray();
            for (var i = 0; i < variantes.Length; i++)
            {
                var url = await SubirAsync(imagenes.Variantes[i], $"variantes.{i}.imagen", intentos, ct);
                variantes[i] = variantes[i] with { ImagenUrl = url };
            }

            // Un fallo inesperado durante el commit puede dejar referencias a las imágenes nuevas.
            descartar = false;
            resultado = await repositorio.GuardarDatosAsync(id,
                datos with { ImagenUrl = imagenPrincipal, Variantes = variantes }, ct);
            descartar = !resultado.Encontrado || resultado.Error is not null;
        }
        catch (ProductoInvalidoException ex)
        {
            descartar = true;
            return new(true, new(ex.Campo, ex.Message));
        }
        finally
        {
            if (descartar && intentos.Count > 0)
            {
                using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                foreach (var imagen in intentos)
                    await almacen.DescartarAsync(imagen, limite.Token);
            }
        }

        if (resultado.ImagenesReemplazadas is { Count: > 0 } reemplazadas)
        {
            using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            await Parallel.ForEachAsync(reemplazadas, new ParallelOptions { MaxDegreeOfParallelism = 4 },
                (url, _) => new ValueTask(almacen.EliminarReemplazadaAsync(url, limite.Token)));
        }

        if (resultado.NuevosStockBajo is { Count: > 0 } variantesBajas)
            await alertas.PublicarAsync(variantesBajas);

        return resultado;
    }

    private async Task<string?> SubirAsync(
        ArchivoImagenDto? archivo, string campo, List<string> intentos, CancellationToken ct)
    {
        if (archivo is null)
            return null;

        var id = $"tiendavasquez/productos/{Guid.NewGuid():N}";
        intentos.Add(id);
        try
        {
            using var contenido = archivo.Abrir();
            return await almacen.SubirAsync(id, contenido, ct);
        }
        catch (AlmacenImagenesException ex)
        {
            throw new ProductoInvalidoException(campo, ex.Message);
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
