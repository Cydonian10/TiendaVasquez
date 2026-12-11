using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class UsuarioDesactivadoConfiguration : IEntityTypeConfiguration<UsuarioDesactivado>
{
    public void Configure(EntityTypeBuilder<UsuarioDesactivado> builder)
    {
        builder.ToTable("usuarios_desactivados");
        builder.HasKey(x => x.UsuarioId);
        builder
            .HasOne<IdentityUser>()
            .WithOne()
            .HasForeignKey<UsuarioDesactivado>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
