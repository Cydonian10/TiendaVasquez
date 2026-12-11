using Microsoft.AspNetCore.Identity;

namespace TiendaVasquez.Infrastructure.Persistence.Seeders;

public static class UsuarioSeeder
{
    public static async Task SeedAsync(UserManager<IdentityUser> users)
    {
        const string email = "admin@tiendavasquez.local";
        const string password = "TiendaVasquez2026!";
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
            };
            var created = await users.CreateAsync(admin, password);
            if (!created.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", created.Errors.Select(e => e.Description))
                );
        }

        if (!await users.IsInRoleAsync(admin, "ADMIN"))
        {
            var assigned = await users.AddToRoleAsync(admin, "ADMIN");
            if (!assigned.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", assigned.Errors.Select(e => e.Description))
                );
        }
    }
}
