namespace TiendaVasquez.Domain.Entities;

public class ProductoUnidadMedida
{
    public Guid ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public Guid UnidadMedidaId { get; set; }
    public UnidadMedida UnidadMedida { get; set; } = null!;
    public decimal FactorConversion { get; set; }
    public bool EsPrincipal { get; set; }
}
