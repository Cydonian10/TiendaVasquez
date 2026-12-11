namespace TiendaVasquez.Domain.Entities;

public class ProductoCategoria
{
    public Guid ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public Guid CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
}
