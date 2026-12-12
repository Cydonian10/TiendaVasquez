namespace TiendaVasquez.Domain.DTOs.Administracion;

public enum PeriodoDashboard { Semana, Mes, Anio }

public record VentasDiaDto(DateTime Dia, decimal Importe, int Cantidad);
public record MovimientoVentasDto(string Etiqueta, DateOnly Fecha, decimal Importe);
public record CostosVentaDto(decimal IngresoConCosto, decimal Costo, int LineasConCosto, int LineasSinCosto);
public record InventarioDto(decimal ValorConocido, int VariantesConCosto, int VariantesSinCosto);
public record ProductoVendidoDto(string Nombre, int Ventas, decimal Importe);
public record StockBajoDto(Guid ProductoId, string Producto, string Sku, decimal Stock, decimal Minimo, string? Unidad = null);
public record EstadoStockBajoDto(int Total, IReadOnlyList<StockBajoDto> Variantes);

public record DashboardDto(PeriodoDashboard Periodo, DateOnly Inicio, DateOnly Fin, DateOnly Hoy,
    int VentasHoy, decimal ImporteHoy, decimal ImportePeriodo, CostosVentaDto CostosVenta, InventarioDto Inventario,
    IReadOnlyList<MovimientoVentasDto> Serie, IReadOnlyList<ProductoVendidoDto> MasVendidos, EstadoStockBajoDto StockBajo);
