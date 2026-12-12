using System.Globalization;
using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Administracion;

public class ConsultarDashboard(IDashboardRepository repositorio, TimeProvider reloj) : ICasoDeUso
{
    private static readonly TimeZoneInfo Zona = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

    public async Task<DashboardDto> Ejecutar(PeriodoDashboard periodo, CancellationToken ct)
    {
        var hoy = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(reloj.GetUtcNow(), Zona).DateTime);
        var (inicio, fin) = periodo switch
        {
            PeriodoDashboard.Mes => (new DateOnly(hoy.Year, hoy.Month, 1), new DateOnly(hoy.Year, hoy.Month, 1).AddMonths(1)),
            PeriodoDashboard.Anio => (new DateOnly(hoy.Year, 1, 1), new DateOnly(hoy.Year + 1, 1, 1)),
            _ => Semana(hoy),
        };

        var desde = AFechaUtc(inicio);
        var hasta = AFechaUtc(fin);
        var dias = (await repositorio.VentasPorDiaAsync(desde, hasta, Zona.Id, ct))
            .ToDictionary(x => DateOnly.FromDateTime(x.Dia));
        var hoyVentas = dias.GetValueOrDefault(hoy);
        var serie = new List<MovimientoVentasDto>();
        for (var fecha = inicio; fecha < fin; fecha = periodo == PeriodoDashboard.Anio ? fecha.AddMonths(1) : fecha.AddDays(1))
        {
            if (periodo == PeriodoDashboard.Anio)
            {
                var siguiente = fecha.AddMonths(1);
                var importe = dias.Where(x => x.Key >= fecha && x.Key < siguiente).Sum(x => x.Value.Importe);
                serie.Add(new(fecha.ToString("MMMM", Cultura), fecha, importe));
            }
            else
            {
                serie.Add(new(fecha.ToString(periodo == PeriodoDashboard.Semana ? "ddd dd/MM" : "dd/MM", Cultura),
                    fecha, dias.GetValueOrDefault(fecha)?.Importe ?? 0));
            }
        }

        return new(periodo, inicio, fin.AddDays(-1), hoy, hoyVentas?.Cantidad ?? 0, hoyVentas?.Importe ?? 0,
            serie.Sum(x => x.Importe), await repositorio.CostosVentaAsync(desde, hasta, ct),
            await repositorio.InventarioAsync(ct), serie, await repositorio.MasVendidosAsync(desde, hasta, ct),
            await repositorio.StockBajoAsync(ct));
    }

    public Task<EstadoStockBajoDto> StockBajo(CancellationToken ct) => repositorio.StockBajoAsync(ct);

    private static (DateOnly Inicio, DateOnly Fin) Semana(DateOnly hoy)
    {
        var inicio = hoy.AddDays(-(((int)hoy.DayOfWeek + 6) % 7));
        return (inicio, inicio.AddDays(7));
    }

    private static DateTime AFechaUtc(DateOnly fecha) =>
        TimeZoneInfo.ConvertTimeToUtc(fecha.ToDateTime(TimeOnly.MinValue), Zona);
}
