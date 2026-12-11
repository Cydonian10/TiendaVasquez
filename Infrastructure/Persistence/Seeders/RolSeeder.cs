using Microsoft.AspNetCore.Identity;

namespace TiendaVasquez.Infrastructure.Persistence.Seeders;

public static class RolSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roles)
    {
        foreach (var role in new[] { "ADMIN", "CLIENTE" })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description))
                    );
            }
        }
    }
}
