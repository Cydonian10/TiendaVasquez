using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

public record DatosUsuario(
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    DateOnly FechaNacimiento,
    string Dni,
    string Email,
    string Password,
    string Rol
);

public record UsuarioDetalle(
    string Id,
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    DateOnly? FechaNacimiento,
    string Dni,
    string Email,
    string Rol
);

public record UsuarioResumen(
    string Id,
    string Email,
    string Nombre,
    string Dni,
    string Rol,
    bool Activo
);

public record ResultadoListadoUsuarios(
    List<UsuarioResumen> Usuarios,
    int Pagina,
    int TotalPaginas,
    string? Buscar,
    string? Rol
);

public record ErrorUsuario(string Campo, string Mensaje);

public record ResultadoUsuario(bool Encontrado, IReadOnlyList<ErrorUsuario> Errores)
{
    public static ResultadoUsuario Exito() => new(true, []);

    public static ResultadoUsuario NoEncontrado() => new(false, []);
}

public class ListarUsuarios(IUsuarioRepository repositorio) : ICasoDeUso
{
    public Task<ResultadoListadoUsuarios> Ejecutar(
        string? buscar,
        string? rol,
        int pagina,
        CancellationToken ct
    ) => repositorio.ListarAsync(buscar, rol, pagina, ct);
}

public class ObtenerUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public Task<UsuarioDetalle?> Ejecutar(string id, CancellationToken ct) =>
        repositorio.ObtenerAsync(id, ct);
}

public class CrearUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public async Task<ResultadoUsuario> Ejecutar(DatosUsuario datos, CancellationToken ct)
    {
        var errores = await ValidacionUsuario.Validar(datos, repositorio, null, ct);
        return errores.Count > 0 ? new(true, errores) : await repositorio.CrearAsync(datos, ct);
    }
}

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

internal static class ValidacionUsuario
{
    public static async Task<List<ErrorUsuario>> Validar(
        DatosUsuario datos,
        IUsuarioRepository repositorio,
        string? id,
        CancellationToken ct
    )
    {
        var errores = new List<ErrorUsuario>();
        if (datos.Rol is not ("ADMIN" or "CLIENTE"))
            errores.Add(new("Rol", "Selecciona un rol válido."));
        if (datos.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            errores.Add(new("FechaNacimiento", "La fecha no puede estar en el futuro."));
        if (await repositorio.ExisteDniAsync(datos.Dni, id, ct))
            errores.Add(new("Dni", "Este DNI ya está registrado."));
        return errores;
    }
}

public class CambiarEstadoUsuario(IUsuarioRepository repositorio) : ICasoDeUso
{
    public Task<ResultadoUsuario> Ejecutar(
        string id,
        string? usuarioActual,
        bool activo,
        CancellationToken ct
    )
    {
        if (!activo && id == usuarioActual)
            return Task.FromResult(
                new ResultadoUsuario(true, [new("", "No puedes desactivar tu propia cuenta.")])
            );
        return repositorio.CambiarEstadoAsync(id, activo, ct);
    }
}
