using TiendaVasquez.Domain.DTOs.Ventas;

namespace TiendaVasquez.Domain.Repository;

public interface IVentaRepository
{
    Task<DescuentoProductoDto?> ObtenerConfiguracionAsync(Guid productoId, CancellationToken ct);
    Task<bool> GuardarConfiguracionAsync(Guid productoId, ConfiguracionDescuentoDto configuracion, CancellationToken ct);
    Task<FiltrosVentaDto> ObtenerFiltrosAsync(CancellationToken ct);
    Task<IReadOnlyList<ClienteVentaDto>> ListarClientesAsync(CancellationToken ct);
    Task<CatalogoVentaDto> ListarCatalogoAsync(CatalogoVentaFiltroDto filtro, int tamanoPagina, CancellationToken ct);
    Task<ResultadoVentaDto> RegistrarAsync(RegistrarVentaDto entrada,
        Func<IReadOnlyDictionary<Guid, DisponibilidadVentaDto>, ClienteVentaDto?, PreparacionVentaDto> preparar, CancellationToken ct);
    Task<IReadOnlyList<ResumenVentaDto>> ListarRecientesAsync(int cantidad, CancellationToken ct);
    Task<HistorialVentaDto> ListarHistorialAsync(DateOnly fecha, DateTime inicioUtc, DateTime finUtc,
        int pagina, int tamanoPagina, CancellationToken ct);
    Task<TicketVentaDto?> ObtenerTicketAsync(Guid id, CancellationToken ct);
}
