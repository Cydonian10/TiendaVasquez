using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Ventas;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Ventas;

public class ConsultarCatalogoVenta(IVentaRepository repositorio) : ICasoDeUso
{
    public Task<FiltrosVentaDto> ObtenerFiltros(CancellationToken ct) => repositorio.ObtenerFiltrosAsync(ct);

    public Task<CatalogoVentaDto> Ejecutar(CatalogoVentaFiltroDto filtro, CancellationToken ct) =>
        repositorio.ListarCatalogoAsync(filtro with { Buscar = filtro.Buscar?.Trim(), Pagina = Math.Max(1, filtro.Pagina) }, 9, ct);
}

public class ConsultarVentas(IVentaRepository repositorio, TimeProvider reloj) : ICasoDeUso
{
    private static readonly TimeZoneInfo ZonaTienda = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");

    public Task<IReadOnlyList<ClienteVentaDto>> Clientes(CancellationToken ct) => repositorio.ListarClientesAsync(ct);

    public Task<IReadOnlyList<ResumenVentaDto>> Recientes(CancellationToken ct) => repositorio.ListarRecientesAsync(5, ct);

    public Task<TicketVentaDto?> Ticket(Guid id, CancellationToken ct) => repositorio.ObtenerTicketAsync(id, ct);

    public Task<HistorialVentaDto> Historial(DateOnly? fecha, int pagina, CancellationToken ct)
    {
        var dia = fecha ?? DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(reloj.GetUtcNow(), ZonaTienda).DateTime);
        var inicio = TimeZoneInfo.ConvertTimeToUtc(dia.ToDateTime(TimeOnly.MinValue), ZonaTienda);
        var fin = dia == DateOnly.MaxValue ? DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc)
            : TimeZoneInfo.ConvertTimeToUtc(dia.AddDays(1).ToDateTime(TimeOnly.MinValue), ZonaTienda);
        return repositorio.ListarHistorialAsync(dia, inicio, fin, Math.Max(1, pagina), 20, ct);
    }

    public static DateTime HoraLocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(utc, ZonaTienda);
}
