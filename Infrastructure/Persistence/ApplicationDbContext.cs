using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext(options)
{
    public DbSet<UsuarioDesactivado> UsuariosDesactivados => Set<UsuarioDesactivado>();
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<UsuarioDesactivado>(entity =>
        {
            entity.ToTable("usuarios_desactivados");
            entity.HasKey(x => x.UsuarioId);
            entity
                .HasOne<Microsoft.AspNetCore.Identity.IdentityUser>()
                .WithOne()
                .HasForeignKey<UsuarioDesactivado>(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("personas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ApellidoPaterno).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ApellidoMaterno).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Dni).HasMaxLength(8).IsRequired();
            entity.HasIndex(x => x.Dni).IsUnique();
            entity.HasIndex(x => x.UsuarioId).IsUnique();
            entity
                .HasOne<Microsoft.AspNetCore.Identity.IdentityUser>()
                .WithOne()
                .HasForeignKey<Persona>(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
