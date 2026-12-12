namespace TiendaVasquez.Domain.Entities;

public class Producto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal? UmbralDescuento { get; set; }
    public decimal? MontoDescuento { get; set; }
    public decimal? StockMinimo { get; set; }
    public Guid MarcaId { get; set; }
    public Marca Marca { get; set; } = null!;
    public ICollection<ProductoCategoria> Categorias { get; set; } = new List<ProductoCategoria>();
    public ICollection<ProductoUnidadMedida> UnidadesMedida { get; set; } = new List<ProductoUnidadMedida>();
    public ICollection<Variante> Variantes { get; set; } = new List<Variante>();
}
