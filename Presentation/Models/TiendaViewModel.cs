namespace TiendaVasquez.Presentation.Models;

public record TiendaViewModel(ArticuloModel[] Productos, string[] Categorias, ArticuloModel[] MasVendidos, RubroModel[] Rubros);
public record ArticuloModel(Guid Id, string Nombre, string Marca, string Imagen, string? Descripcion,
    string[] Categorias, VarianteTiendaModel[] Variantes);
public record VarianteTiendaModel(Guid Id, string Sku, string Imagen, string Nombre, decimal Precio, decimal Stock);
public record RubroModel(string Nombre, string Imagen, Guid[] Productos);
