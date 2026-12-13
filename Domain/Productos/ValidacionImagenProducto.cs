using TiendaVasquez.Domain.DTOs.Productos;

namespace TiendaVasquez.Domain.Productos;

internal static class ValidacionImagenProducto
{
    private const int MiB = 1024 * 1024;

    public static async Task ValidarAsync(ImagenesProductoDto imagenes, CancellationToken ct)
    {
        var total = imagenes.Variantes.Sum(x => x?.Longitud ?? 0) + (imagenes.Producto?.Longitud ?? 0);
        if (total > 24 * MiB)
            throw new ProductoInvalidoException("", "Las imágenes no deben superar 24 MB en total por guardado.");

        await ValidarArchivoAsync(imagenes.Producto, "imagen", ct);
        for (var i = 0; i < imagenes.Variantes.Count; i++)
            await ValidarArchivoAsync(imagenes.Variantes[i], $"variantes.{i}.imagen", ct);
    }

    private static async Task ValidarArchivoAsync(ArchivoImagenDto? archivo, string campo, CancellationToken ct)
    {
        if (archivo is null)
            return;
        if (archivo.Longitud is < 12 or > 5 * MiB)
            throw new ProductoInvalidoException(campo, "Selecciona una imagen válida de hasta 5 MB.");

        using var contenido = archivo.Abrir();
        var cabecera = new byte[12];
        var leidos = await contenido.ReadAtLeastAsync(cabecera, cabecera.Length, false, cancellationToken: ct);
        if (leidos != cabecera.Length || !EsImagen(cabecera))
            throw new ProductoInvalidoException(campo, "Selecciona una imagen JPG, PNG o WebP.");
    }

    private static bool EsImagen(ReadOnlySpan<byte> cabecera) =>
        cabecera.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ||
        cabecera.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ||
        (cabecera.StartsWith("RIFF"u8) && cabecera[8..].SequenceEqual("WEBP"u8));
}
