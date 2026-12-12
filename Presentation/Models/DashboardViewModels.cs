namespace TiendaVasquez.Presentation.Models;

public record DashboardViewModel(string Periodo, string Rango, string FechaHoy, int VentasHoy, string ImporteHoy,
    string ImportePeriodo, string Inventario, int VariantesSinCosto, string CostoVendido, string GananciaBruta,
    int LineasSinCosto, IReadOnlyList<VentasBarraViewModel> Serie, IReadOnlyList<ProductoVendidoViewModel> MasVendidos,
    StockBajoViewModel StockBajo);

public record VentasBarraViewModel(string Etiqueta, string Fecha, decimal Importe, string ImporteSoles);
public record ProductoVendidoViewModel(string Nombre, int Ventas, string Importe);
public record StockBajoViewModel(int Total, IReadOnlyList<VarianteStockBajoViewModel> Variantes);
public record VarianteStockBajoViewModel(Guid ProductoId, string Producto, string Sku, string Stock, string Minimo, string? Unidad);
