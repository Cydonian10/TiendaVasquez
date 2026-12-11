using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Productos;

public record ResultadoListadoProductos(
    IReadOnlyList<Producto> Productos, string? Buscar, int Pagina, int TotalPaginas, int TotalProductos);

public class ListarProductos(IProductoRepository repositorio) : ICasoDeUso
{
    private const int TamanoPagina = 10;

    public async Task<ResultadoListadoProductos> Ejecutar(string? buscar, int pagina, CancellationToken ct)
    {
        buscar = string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim();
        pagina = Math.Clamp(pagina, 1, int.MaxValue / TamanoPagina);
        var (productos, total) = await repositorio.ListarAsync(buscar, pagina, TamanoPagina, ct);
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        if (pagina > totalPaginas)
        {
            pagina = totalPaginas;
            (productos, total) = await repositorio.ListarAsync(buscar, pagina, TamanoPagina, ct);
            totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        }

        return new(productos, buscar, pagina, totalPaginas, total);
    }
}
