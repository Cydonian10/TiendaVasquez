namespace TiendaVasquez.Domain.Entities;

public enum MedioPago { Efectivo = 1, Yape, Plin }

public enum TipoDescuentoVenta { Ninguno, Manual, Volumen }

public class Venta
{
    public Guid Id { get; set; }
    public long Numero { get; set; }
    public DateTime FechaUtc { get; set; }
    public string UsuarioId { get; set; } = "";
    public string Vendedor { get; set; } = "";
    public string? ClienteId { get; set; }
    public string? ClienteNombre { get; set; }
    public MedioPago MedioPago { get; set; }
    public decimal Total { get; set; }
    public decimal? EfectivoRecibido { get; set; }
    public decimal? Vuelto { get; set; }
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}

public class DetalleVenta
{
    public Guid VentaId { get; set; }
    public int Linea { get; set; }
    public Guid VarianteId { get; set; }
    public Guid? ProductoId { get; set; }
    public decimal? CostoUnitarioPrincipal { get; set; }
    public Guid UnidadMedidaId { get; set; }
    public string Producto { get; set; } = "";
    public string Variante { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Unidad { get; set; } = "";
    public decimal Factor { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CantidadPrincipal { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public TipoDescuentoVenta TipoDescuento { get; set; }
    public decimal Descuento { get; set; }
}
