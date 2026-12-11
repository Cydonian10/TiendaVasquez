using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

public class ObtenerUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public Task<UsuarioDetalle?> Ejecutar(string id, CancellationToken ct) =>
        repositorio.ObtenerAsync(id, ct);
}
