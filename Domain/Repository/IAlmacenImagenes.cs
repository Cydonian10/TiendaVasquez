namespace TiendaVasquez.Domain.Repository;

public interface IAlmacenImagenes
{
    Task<string> SubirAsync(string id, Stream contenido, CancellationToken ct);
    Task DescartarAsync(string id, CancellationToken ct);
    Task EliminarReemplazadaAsync(string url, CancellationToken ct);
}

public sealed class AlmacenImagenesException(string mensaje) : Exception(mensaje);
