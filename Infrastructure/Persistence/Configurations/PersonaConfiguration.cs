using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("personas");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ApellidoPaterno).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ApellidoMaterno).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Dni).HasMaxLength(8).IsRequired();
        builder.HasIndex(x => x.Dni).IsUnique();
        builder.HasIndex(x => x.UsuarioId).IsUnique();
        builder
            .HasOne<IdentityUser>()
            .WithOne()
            .HasForeignKey<Persona>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
