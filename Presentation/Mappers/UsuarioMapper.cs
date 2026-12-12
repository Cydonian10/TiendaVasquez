using TiendaVasquez.Domain.DTOs.Usuarios;
using TiendaVasquez.Models;

namespace TiendaVasquez.Presentation.Mappers;

public static class UsuarioMapper
{
    public static DatosUsuarioDto ADatos(UsuarioFormulario f) =>
        new(
            f.Nombre,
            f.ApellidoPaterno,
            f.ApellidoMaterno,
            f.FechaNacimiento!.Value,
            f.Dni,
            f.Email,
            f.Password,
            f.Rol
        );

    public static UsuarioFormulario AFormulario(UsuarioDetalleDto u) =>
        new()
        {
            Nombre = u.Nombre,
            ApellidoPaterno = u.ApellidoPaterno,
            ApellidoMaterno = u.ApellidoMaterno,
            FechaNacimiento = u.FechaNacimiento,
            Dni = u.Dni,
            Email = u.Email,
            Rol = u.Rol,
        };

    public static UsuariosListado AListado(ResultadoListadoUsuariosDto r) =>
        new(
            r.Usuarios.Select(u => new UsuarioFila(u.Id, u.Email, u.Nombre, u.Dni, u.Rol, u.Activo))
                .ToList(),
            r.Pagina,
            r.TotalPaginas,
            r.Buscar,
            r.Rol
        );
}
