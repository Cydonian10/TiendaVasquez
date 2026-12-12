using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

public class CambiarEstadoUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public Task<ResultadoUsuarioDto> Ejecutar(
        string id,
        string? usuarioActual,
        bool activo,
        CancellationToken ct
    )
    {
        if (!activo && id == usuarioActual)
            return Task.FromResult(
                new ResultadoUsuarioDto(true, [new("", "No puedes desactivar tu propia cuenta.")])
            );
        return repositorio.CambiarEstadoAsync(id, activo, ct);
    }
}
