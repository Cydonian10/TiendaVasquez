using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class UsuarioDtoMapper
{
    public static UsuarioResumenDto AResumen(
        string id,
        string? email,
        Persona? persona,
        IEnumerable<string> roles,
        bool activo
    ) =>
        new(
            id,
            email ?? "",
            persona is null
                ? "Sin datos de persona"
                : $"{persona.Nombre} {persona.ApellidoPaterno} {persona.ApellidoMaterno}",
            persona?.Dni ?? "—",
            string.Join(", ", roles),
            activo
        );

    public static UsuarioDetalleDto ADetalle(
        string id,
        string? email,
        Persona? persona,
        IEnumerable<string> roles
    ) =>
        new(
            id,
            persona?.Nombre ?? "",
            persona?.ApellidoPaterno ?? "",
            persona?.ApellidoMaterno ?? "",
            persona?.FechaNacimiento,
            persona?.Dni ?? "",
            email ?? "",
            roles.Contains("ADMIN") ? "ADMIN" : "CLIENTE"
        );
}
