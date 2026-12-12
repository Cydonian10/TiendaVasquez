using TiendaVasquez.Domain.DTOs.Administracion;

namespace TiendaVasquez.Domain.Repository;

public interface IDashboardRepository
{
    Task<IReadOnlyList<VentasDiaDto>> VentasPorDiaAsync(DateTime inicioUtc, DateTime finUtc, string zona, CancellationToken ct);
    Task<CostosVentaDto> CostosVentaAsync(DateTime inicioUtc, DateTime finUtc, CancellationToken ct);
    Task<InventarioDto> InventarioAsync(CancellationToken ct);
    Task<IReadOnlyList<ProductoVendidoDto>> MasVendidosAsync(DateTime inicioUtc, DateTime finUtc, CancellationToken ct);
    Task<EstadoStockBajoDto> StockBajoAsync(CancellationToken ct);
}

public interface IAlertasStock
{
    Task PublicarAsync(IReadOnlyList<StockBajoDto> variantes);
}
