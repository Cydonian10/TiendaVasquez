using TiendaVasquez.Domain.DTOs.Usuarios;

namespace TiendaVasquez.Domain.Repository;

public interface IUsuarioRepository
{
    Task<ResultadoListadoUsuariosDto> ListarAsync(
        string? buscar,
        string? rol,
        int pagina,
        CancellationToken ct
    );
    Task<UsuarioDetalleDto?> ObtenerAsync(string id, CancellationToken ct);
    Task<bool> ExisteDniAsync(string dni, string? excluirId, CancellationToken ct);
    Task<bool> EstaActivoAsync(string id, CancellationToken ct);
    Task<ResultadoUsuarioDto> CambiarEstadoAsync(string id, bool activo, CancellationToken ct);
    Task<ResultadoUsuarioDto> CrearAsync(DatosUsuarioDto datos, CancellationToken ct);
    Task<ResultadoUsuarioDto> ActualizarAsync(string id, DatosUsuarioDto datos, CancellationToken ct);
}
