using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class VarianteConfiguration : IEntityTypeConfiguration<Variante>
{
    public void Configure(EntityTypeBuilder<Variante> builder)
    {
        builder.ToTable("variantes", table =>
        {
            table.HasCheckConstraint("ck_variante_precio_compra_no_negativo", "\"PrecioCompra\" >= 0");
            table.HasCheckConstraint("ck_variante_precio_no_negativo", "\"Precio\" >= 0");
            table.HasCheckConstraint("ck_variante_stock_no_negativo", "\"Stock\" >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Sku).IsRequired();
        builder.HasIndex(x => x.Sku).IsUnique();
        builder.Property(x => x.FirmaAtributos).IsRequired();
        builder.HasIndex(x => new { x.ProductoId, x.FirmaAtributos }).IsUnique();
        builder.Property(x => x.Precio).HasPrecision(18, 2);
        builder.Property(x => x.PrecioCompra).HasPrecision(18, 2);
        builder.Property(x => x.Stock).HasPrecision(18, 4);
        builder.HasOne(x => x.Producto).WithMany(x => x.Variantes)
            .HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Cascade);
    }
}
