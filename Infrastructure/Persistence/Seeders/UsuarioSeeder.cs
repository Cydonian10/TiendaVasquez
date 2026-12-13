using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TiendaVasquez.Infrastructure.Persistence.Seeders;

public static class UsuarioSeeder
{
    public static async Task SeedAsync(UserManager<IdentityUser> users, string? email, string? password)
    {
        email = email?.Trim();
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            return;

        if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email) ||
            string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Configura UserAdmin:AdminUser con un correo válido y UserAdmin:AdminPassword con la contraseña inicial.");

        var admin = await users.FindByEmailAsync(email);
        if (admin is not null)
        {
            if (!await users.IsInRoleAsync(admin, "ADMIN"))
                throw new InvalidOperationException("El correo de UserAdmin:AdminUser ya pertenece a un usuario sin rol ADMIN.");

            return;
        }

        admin = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
        };
        var created = await users.CreateAsync(admin, password);
        if (!created.Succeeded)
            throw new InvalidOperationException(
                "No se pudo crear el administrador inicial. " + string.Join(" ", created.Errors.Select(e => e.Description))
            );

        var assigned = await users.AddToRoleAsync(admin, "ADMIN");
        if (!assigned.Succeeded)
            throw new InvalidOperationException(
                "No se pudo asignar el rol ADMIN. " + string.Join(" ", assigned.Errors.Select(e => e.Description))
            );
    }
}
