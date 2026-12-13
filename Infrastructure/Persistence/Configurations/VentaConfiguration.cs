using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("ventas", tabla =>
        {
            tabla.HasCheckConstraint("ck_venta_total", "\"Total\" >= 0");
            tabla.HasCheckConstraint("ck_venta_pago",
                """
                ("MedioPago" = 1 AND "EfectivoRecibido" IS NOT NULL AND "Vuelto" IS NOT NULL
                    AND "EfectivoRecibido" >= "Total" AND "Vuelto" = "EfectivoRecibido" - "Total")
                OR ("MedioPago" IN (2, 3) AND "EfectivoRecibido" IS NULL AND "Vuelto" IS NULL)
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Numero).UseIdentityAlwaysColumn();
        builder.HasIndex(x => x.Numero).IsUnique();
        builder.HasIndex(x => new { x.FechaUtc, x.Numero });
        builder.Property(x => x.Total).HasPrecision(18, 2);
        builder.Property(x => x.EfectivoRecibido).HasPrecision(18, 2);
        builder.Property(x => x.Vuelto).HasPrecision(18, 2);
        builder.HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(x => x.Detalles).WithOne().HasForeignKey(x => x.VentaId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.ToTable("venta_detalles", tabla =>
        {
            tabla.HasCheckConstraint("ck_detalle_venta_cantidades",
                """
                "Cantidad" > 0 AND "Factor" > 0 AND "CantidadPrincipal" = "Cantidad" * "Factor"
                """);
            tabla.HasCheckConstraint("ck_detalle_venta_importes",
                """
                "PrecioUnitario" >= 0 AND "Subtotal" = round("Cantidad" * "PrecioUnitario", 2)
                """);
        });
        builder.HasKey(x => new { x.VentaId, x.Linea });
        builder.ToTable(tabla => tabla.HasCheckConstraint("ck_detalle_venta_descuento",
            """
            "Descuento" >= 0 AND "Descuento" <= "Subtotal"
                AND (("TipoDescuento" = 0 AND "Descuento" = 0) OR "TipoDescuento" = 1
                    OR ("TipoDescuento" = 2 AND "Descuento" > 0))
            """));
        builder.Property(x => x.Descuento).HasPrecision(18, 2);
        builder.Property(x => x.Factor).HasPrecision(18, 4);
        builder.Property(x => x.Cantidad).HasPrecision(18, 4);
        builder.Property(x => x.CantidadPrincipal).HasPrecision(18, 4);
        builder.Property(x => x.PrecioUnitario).HasPrecision(18, 2);
        builder.Property(x => x.CostoUnitarioPrincipal).HasPrecision(18, 2);
        builder.Property(x => x.Subtotal).HasPrecision(18, 2);
    }
}
