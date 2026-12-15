using ConexaoSolidaria.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ConexaoSolidaria.Infra.Configuracoes;

public class DoacaoConfiguracao : IEntityTypeConfiguration<Doacao>
{
    public void Configure(EntityTypeBuilder<Doacao> builder)
    {
        builder.ToTable("Doacoes");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.DataDoacao).IsRequired();
        builder.Property(d => d.Valor).IsRequired().HasColumnType("decimal(18,2)");

        
    }
}
