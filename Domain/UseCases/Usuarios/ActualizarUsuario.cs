using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

public class ActualizarUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public async Task<ResultadoUsuario> Ejecutar(
        string id,
        string? usuarioActual,
        DatosUsuario datos,
        CancellationToken ct
    )
    {
        if (await repositorio.ObtenerAsync(id, ct) is null)
            return ResultadoUsuario.NoEncontrado();
        var errores = await ValidacionUsuario.Validar(datos, repositorio, id, ct);
        if (id == usuarioActual && datos.Rol != "ADMIN")
            errores.Add(new("Rol", "No puedes quitar tu propio rol de administrador."));
        return errores.Count > 0
            ? new(true, errores)
            : await repositorio.ActualizarAsync(id, datos, ct);
    }
}
