using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

public class CrearUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public async Task<ResultadoUsuarioDto> Ejecutar(DatosUsuarioDto datos, CancellationToken ct)
    {
        var errores = await ValidacionUsuario.Validar(datos, repositorio, null, ct);
        return errores.Count > 0 ? new(true, errores) : await repositorio.CrearAsync(datos, ct);
    }
}
