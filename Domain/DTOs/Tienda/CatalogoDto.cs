namespace TiendaVasquez.Domain.DTOs.Tienda;

public record ArticuloDto(Guid Id, string Nombre, string Marca, string? Imagen, string? Descripcion,
    string[] Categorias, VarianteTiendaDto[] Variantes, decimal Vendido);

public record VarianteTiendaDto(Guid Id, string Sku, string? Imagen, string Atributos, decimal Precio, decimal Stock);
