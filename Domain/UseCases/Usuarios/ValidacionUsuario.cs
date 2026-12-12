using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Usuarios;

internal static class ValidacionUsuario
{
    public static async Task<List<ErrorUsuarioDto>> Validar(
        DatosUsuarioDto datos,
        IUsuarioRepository repositorio,
        string? id,
        CancellationToken ct
    )
    {
        var errores = new List<ErrorUsuarioDto>();
        if (datos.Rol is not ("ADMIN" or "CLIENTE"))
            errores.Add(new("Rol", "Selecciona un rol válido."));
        if (datos.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            errores.Add(new("FechaNacimiento", "La fecha no puede estar en el futuro."));
        if (await repositorio.ExisteDniAsync(datos.Dni, id, ct))
            errores.Add(new("Dni", "Este DNI ya está registrado."));
        return errores;
    }
}
