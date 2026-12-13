namespace TiendaVasquez.Domain.DTOs.Productos;

public record ArchivoImagenDto(long Longitud, Func<Stream> Abrir);
public record ImagenesProductoDto(ArchivoImagenDto? Producto, IReadOnlyList<ArchivoImagenDto?> Variantes);
