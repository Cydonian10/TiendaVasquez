using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Domain.UseCases.Usuarios;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class UsuarioRepository(ApplicationDbContext db, UserManager<IdentityUser> users)
    : IUsuarioRepository
{
    public async Task<ResultadoListadoUsuarios> ListarAsync(
        string? buscar,
        string? rol,
        int pagina,
        CancellationToken ct
    )
    {
        buscar = buscar?.Trim();
        var query =
            from u in db.Users
            join p in db.Personas on u.Id equals p.UsuarioId into personas
            from p in personas.DefaultIfEmpty()
            select new { u, p };
        if (!string.IsNullOrEmpty(buscar))
        {
            var term = buscar.ToLower();
            query = query.Where(x =>
                x.u.Email!.ToLower().Contains(term)
                || (
                    x.p != null
                    && (
                        x.p.Nombre.ToLower().Contains(term)
                        || x.p.ApellidoPaterno.ToLower().Contains(term)
                        || x.p.ApellidoMaterno.ToLower().Contains(term)
                        || x.p.Dni.Contains(term)
                    )
                )
            );
        }
        if (rol is "ADMIN" or "CLIENTE")
            query = query.Where(x =>
                db.UserRoles.Any(ur =>
                    ur.UserId == x.u.Id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == rol)
                )
            );
        var count = await query.CountAsync(ct);
        var pages = Math.Max(1, (count + 9) / 10);
        pagina = Math.Clamp(pagina, 1, pages);
        var entries = await query
            .OrderBy(x => x.u.Email)
            .Skip((pagina - 1) * 10)
            .Take(10)
            .ToListAsync(ct);
        var ids = entries.Select(x => x.u.Id).ToList();
        var inactivos = await db
            .UsuariosDesactivados.Where(x => ids.Contains(x.UsuarioId))
            .Select(x => x.UsuarioId)
            .ToListAsync(ct);
        var rows = new List<UsuarioResumen>();
        foreach (var x in entries)
            rows.Add(
                new(
                    x.u.Id,
                    x.u.Email ?? "",
                    x.p == null
                        ? "Sin datos de persona"
                        : $"{x.p.Nombre} {x.p.ApellidoPaterno} {x.p.ApellidoMaterno}",
                    x.p?.Dni ?? "—",
                    string.Join(", ", await users.GetRolesAsync(x.u)),
                    !inactivos.Contains(x.u.Id)
                )
            );
        return new(rows, pagina, pages, buscar, rol);
    }

    public async Task<UsuarioDetalle?> ObtenerAsync(string id, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null)
            return null;
        var p = await db.Personas.SingleOrDefaultAsync(p => p.UsuarioId == id, ct);
        var roles = await users.GetRolesAsync(user);
        return new(
            id,
            p?.Nombre ?? "",
            p?.ApellidoPaterno ?? "",
            p?.ApellidoMaterno ?? "",
            p?.FechaNacimiento,
            p?.Dni ?? "",
            user.Email ?? "",
            roles.Contains("ADMIN") ? "ADMIN" : "CLIENTE"
        );
    }

    public Task<bool> ExisteDniAsync(string dni, string? excluirId, CancellationToken ct) =>
        db.Personas.AnyAsync(p => p.Dni == dni && p.UsuarioId != excluirId, ct);

    public async Task<bool> EstaActivoAsync(string id, CancellationToken ct) =>
        !await db.UsuariosDesactivados.AnyAsync(x => x.UsuarioId == id, ct);

    public async Task<ResultadoUsuario> CambiarEstadoAsync(
        string id,
        bool activo,
        CancellationToken ct
    )
    {
        if (await users.FindByIdAsync(id) is null)
            return ResultadoUsuario.NoEncontrado();
        var desactivado = await db.UsuariosDesactivados.FindAsync([id], ct);
        if (activo && desactivado is not null)
            db.UsuariosDesactivados.Remove(desactivado);
        if (!activo && desactivado is null)
            db.UsuariosDesactivados.Add(new UsuarioDesactivado { UsuarioId = id });
        await db.SaveChangesAsync(ct);
        return ResultadoUsuario.Exito();
    }

    public async Task<ResultadoUsuario> CrearAsync(DatosUsuario datos, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var user = new IdentityUser { UserName = datos.Email.Trim(), Email = datos.Email.Trim() };
        var result = await users.CreateAsync(user, datos.Password);
        if (!result.Succeeded)
            return Errores(result);
        result = await users.AddToRoleAsync(user, datos.Rol);
        if (!result.Succeeded)
            return Errores(result);
        var persona = new Persona { UsuarioId = user.Id };
        Asignar(persona, datos);
        db.Personas.Add(persona);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ResultadoUsuario.Exito();
    }

    public async Task<ResultadoUsuario> ActualizarAsync(
        string id,
        DatosUsuario datos,
        CancellationToken ct
    )
    {
        var user = await users.FindByIdAsync(id);
        if (user is null)
            return ResultadoUsuario.NoEncontrado();
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        user.Email = datos.Email.Trim();
        user.UserName = datos.Email.Trim();
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded)
            return Errores(result);
        var current = await users.GetRolesAsync(user);
        var remove = current
            .Where(r => r is "ADMIN" or "CLIENTE")
            .Where(r => r != datos.Rol)
            .ToArray();
        if (remove.Length > 0)
        {
            result = await users.RemoveFromRolesAsync(user, remove);
            if (!result.Succeeded)
                return Errores(result);
        }
        if (!current.Contains(datos.Rol))
        {
            result = await users.AddToRoleAsync(user, datos.Rol);
            if (!result.Succeeded)
                return Errores(result);
        }
        var persona = await db.Personas.SingleOrDefaultAsync(p => p.UsuarioId == id, ct);
        if (persona is null)
        {
            persona = new Persona { UsuarioId = id };
            db.Personas.Add(persona);
        }
        Asignar(persona, datos);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ResultadoUsuario.Exito();
    }

    private static ResultadoUsuario Errores(IdentityResult result) =>
        new(
            true,
            result
                .Errors.Select(e =>
                    e.Code switch
                    {
                        "DuplicateEmail" or "DuplicateUserName" => new ErrorUsuario(
                            "Email",
                            "Este correo electrónico ya está registrado."
                        ),
                        "InvalidEmail" or "InvalidUserName" => new ErrorUsuario(
                            "Email",
                            "Escribe un correo electrónico válido."
                        ),
                        "PasswordTooShort" => new ErrorUsuario(
                            "Password",
                            "La contraseña es demasiado corta."
                        ),
                        "PasswordRequiresNonAlphanumeric" => new ErrorUsuario(
                            "Password",
                            "La contraseña debe incluir un carácter especial."
                        ),
                        "PasswordRequiresDigit" => new ErrorUsuario(
                            "Password",
                            "La contraseña debe incluir un número."
                        ),
                        "PasswordRequiresLower" => new ErrorUsuario(
                            "Password",
                            "La contraseña debe incluir una letra minúscula."
                        ),
                        "PasswordRequiresUpper" => new ErrorUsuario(
                            "Password",
                            "La contraseña debe incluir una letra mayúscula."
                        ),
                        "PasswordRequiresUniqueChars" => new ErrorUsuario(
                            "Password",
                            "La contraseña debe incluir más caracteres diferentes."
                        ),
                        _ => new ErrorUsuario(
                            "",
                            "No se pudo guardar la cuenta. Inténtalo de nuevo."
                        ),
                    }
                )
                .Distinct()
                .ToList()
        );

    private static void Asignar(Persona p, DatosUsuario d)
    {
        p.Nombre = d.Nombre.Trim();
        p.ApellidoPaterno = d.ApellidoPaterno.Trim();
        p.ApellidoMaterno = d.ApellidoMaterno.Trim();
        p.Dni = d.Dni;
        p.FechaNacimiento = d.FechaNacimiento;
    }
}
