using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class ProductoUnidadMedidaConfiguration : IEntityTypeConfiguration<ProductoUnidadMedida>
{
    public void Configure(EntityTypeBuilder<ProductoUnidadMedida> builder)
    {
        builder.ToTable("producto_unidades_medida", table =>
        {
            table.HasCheckConstraint("ck_producto_unidad_factor_positivo", "\"FactorConversion\" > 0");
            table.HasCheckConstraint("ck_producto_unidad_principal_factor", "NOT \"EsPrincipal\" OR \"FactorConversion\" = 1");
        });
        builder.HasKey(x => new { x.ProductoId, x.UnidadMedidaId });
        builder.Property(x => x.FactorConversion).HasPrecision(18, 4);
        builder.HasIndex(x => x.ProductoId).IsUnique().HasFilter("\"EsPrincipal\"");
        builder.HasOne(x => x.Producto).WithMany(x => x.UnidadesMedida)
            .HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.UnidadMedida).WithMany()
            .HasForeignKey(x => x.UnidadMedidaId).OnDelete(DeleteBehavior.Restrict);
    }
}
