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
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<ProductoCategoria> ProductoCategorias => Set<ProductoCategoria>();
    public DbSet<ProductoUnidadMedida> ProductoUnidadesMedida => Set<ProductoUnidadMedida>();
    public DbSet<Variante> Variantes => Set<Variante>();
    public DbSet<Atributo> Atributos => Set<Atributo>();
    public DbSet<ValorAtributo> ValoresAtributo => Set<ValorAtributo>();
    public DbSet<VarianteAtributo> VarianteAtributos => Set<VarianteAtributo>();
    public DbSet<Venta> Ventas => Set<Venta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
