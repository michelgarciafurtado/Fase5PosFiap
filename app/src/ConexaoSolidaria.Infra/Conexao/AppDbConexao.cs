using ConexaoSolidaria.Dominio.Agregados;
using ConexaoSolidaria.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Conexao;

public class AppDbConexao :DbContext
{
    public AppDbConexao(DbContextOptions<AppDbConexao> options) : base(options)
    {
    }

    public DbSet<Campanha> Campanhas { get; set; }
    public DbSet<Doacao> Doacoes { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbConexao).Assembly);
    }
}
