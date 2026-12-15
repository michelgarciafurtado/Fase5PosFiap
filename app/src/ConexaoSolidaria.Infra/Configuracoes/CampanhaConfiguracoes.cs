using ConexaoSolidaria.Dominio.Agregados;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConexaoSolidaria.Infra.Configuracoes;

public class CampanhaConfiguracoes:IEntityTypeConfiguration<Campanha>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Campanha> builder)
    {
        builder.ToTable("Campanhas");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Titulo).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Descricao).IsRequired().HasMaxLength(500);
        builder.Property(c => c.DataInicio).IsRequired();
        builder.Property(c => c.DataFim).IsRequired();
        builder.Property(c => c.StatusCampanha).IsRequired();
        
        builder.Ignore(c => c.ValorArrecadado);

        builder.HasMany(c => c.Doacoes)
               .WithOne()
               .HasForeignKey(c => c.CampanhaId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
