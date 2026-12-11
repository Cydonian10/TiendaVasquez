using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("productos");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired();
        builder.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProductoCategoriaConfiguration : IEntityTypeConfiguration<ProductoCategoria>
{
    public void Configure(EntityTypeBuilder<ProductoCategoria> builder)
    {
        builder.ToTable("producto_categorias");
        builder.HasKey(x => new { x.ProductoId, x.CategoriaId });
        builder.HasOne(x => x.Producto).WithMany(x => x.Categorias)
            .HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Categoria).WithMany()
            .HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
    }
}
