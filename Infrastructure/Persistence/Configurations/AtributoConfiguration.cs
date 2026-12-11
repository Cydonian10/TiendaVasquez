using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Infrastructure.Persistence.Configurations;

public class AtributoConfiguration : IEntityTypeConfiguration<Atributo>
{
    public void Configure(EntityTypeBuilder<Atributo> builder)
    {
        builder.ToTable("atributos");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired();
    }
}

public class ValorAtributoConfiguration : IEntityTypeConfiguration<ValorAtributo>
{
    public void Configure(EntityTypeBuilder<ValorAtributo> builder)
    {
        builder.ToTable("valores_atributo");
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.AtributoId, x.Id });
        builder.Property(x => x.Valor).IsRequired();
        builder.HasOne(x => x.Atributo).WithMany().HasForeignKey(x => x.AtributoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class VarianteAtributoConfiguration : IEntityTypeConfiguration<VarianteAtributo>
{
    public void Configure(EntityTypeBuilder<VarianteAtributo> builder)
    {
        builder.ToTable("variante_atributos");
        builder.HasKey(x => new { x.VarianteId, x.AtributoId });
        builder.HasOne(x => x.Variante).WithMany(x => x.Atributos)
            .HasForeignKey(x => x.VarianteId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Atributo).WithMany().HasForeignKey(x => x.AtributoId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ValorAtributo).WithMany()
            .HasForeignKey(x => new { x.AtributoId, x.ValorAtributoId })
            .HasPrincipalKey(x => new { x.AtributoId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
