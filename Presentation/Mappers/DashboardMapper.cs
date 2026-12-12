using System.Globalization;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

internal static class DashboardMapper
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

    public static DashboardViewModel AVista(DashboardDto datos)
    {
        var costos = datos.CostosVenta;
        var hayCosto = costos.LineasConCosto > 0 || costos.LineasSinCosto == 0;
        var costo = decimal.Round(costos.Costo, 2, MidpointRounding.AwayFromZero);
        return new(datos.Periodo switch
            {
                PeriodoDashboard.Anio => "anio",
                PeriodoDashboard.Mes => "mes",
                _ => "semana",
            }, $"{datos.Inicio:dd/MM/yyyy} al {datos.Fin:dd/MM/yyyy}", datos.Hoy.ToString("dd/MM/yyyy", Cultura),
            datos.VentasHoy, Soles(datos.ImporteHoy), Soles(datos.ImportePeriodo),
            datos.Inventario.VariantesConCosto == 0 && datos.Inventario.VariantesSinCosto > 0 ? "—" : Soles(datos.Inventario.ValorConocido),
            datos.Inventario.VariantesSinCosto, hayCosto ? Soles(costo) : "—",
            hayCosto ? Soles(costos.IngresoConCosto - costo) : "—", costos.LineasSinCosto,
            datos.Serie.Select(x => new VentasBarraViewModel(x.Etiqueta, x.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                x.Importe, Soles(x.Importe))).ToList(),
            datos.MasVendidos.Select(x => new ProductoVendidoViewModel(x.Nombre, x.Ventas, Soles(x.Importe))).ToList(),
            AStockBajo(datos.StockBajo));
    }

    public static StockBajoViewModel AStockBajo(EstadoStockBajoDto estado) => new(estado.Total,
        estado.Variantes.Select(x => new VarianteStockBajoViewModel(x.ProductoId, x.Producto, x.Sku,
            x.Stock.ToString("0.####", Cultura), x.Minimo.ToString("0.####", Cultura), x.Unidad)).ToList());

    private static string Soles(decimal importe) => $"S/ {importe.ToString("N2", Cultura)}";
}
