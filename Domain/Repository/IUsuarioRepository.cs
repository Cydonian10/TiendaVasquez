using TiendaVasquez.Domain.UseCases.Usuarios;
namespace TiendaVasquez.Domain.Repository;
public interface IUsuarioRepository
{
    Task<ResultadoListadoUsuarios> ListarAsync(string? buscar, string? rol, int pagina, CancellationToken ct);
    Task<UsuarioDetalle?> ObtenerAsync(string id, CancellationToken ct);
    Task<bool> ExisteDniAsync(string dni, string? excluirId, CancellationToken ct);
    Task<ResultadoUsuario> CrearAsync(DatosUsuario datos, CancellationToken ct);
    Task<ResultadoUsuario> ActualizarAsync(string id, DatosUsuario datos, CancellationToken ct);
}
