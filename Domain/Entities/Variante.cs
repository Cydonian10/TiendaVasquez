namespace TiendaVasquez.Domain.Entities;

public class Variante
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public string Sku { get; set; } = "";
    public decimal Precio { get; set; }
    public decimal? PrecioCompra { get; set; }
    public decimal Stock { get; set; }
    public string? ImagenUrl { get; set; }
    public string FirmaAtributos { get; set; } = "";
    public ICollection<VarianteAtributo> Atributos { get; set; } = new List<VarianteAtributo>();
}
