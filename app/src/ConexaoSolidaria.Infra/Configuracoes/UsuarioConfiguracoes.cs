using ConexaoSolidaria.Dominio.Entidades;
using ConexaoSolidaria.Dominio.ObjetosValor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Configuracoes;

public class UsuarioConfiguracoes : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.HasIndex(u => u.Cpf.Numero).IsUnique();
        builder.Property(u => u.Cpf)
             .HasConversion(
                cpf => cpf.Numero,
                numero => new Cpf(numero))
            .HasColumnName("Cpf")
            .HasMaxLength(11)
            .IsRequired();

        builder.HasIndex(u => u.Email).IsUnique();

    }
}
