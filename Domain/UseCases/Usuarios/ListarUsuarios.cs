using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

public class ListarUsuarios(IUsuarioRepository repositorio) : ICasoDeUso
{
    public Task<ResultadoListadoUsuariosDto> Ejecutar(
        string? buscar,
        string? rol,
        int pagina,
        CancellationToken ct
    ) => repositorio.ListarAsync(buscar, rol, pagina, ct);
}
