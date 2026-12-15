using ConexaoSolidaria.Dominio.ObjetosValor;
using ConexaoSolidaria.Dominio.Validacoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Entidades;

public class Usuario
{
    private string cpf;
    private int role;

    public Guid Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public Cpf Cpf { get; set; }
    public string Senha { get; set; }
    public TipoUsuarioEnum Role { get; set; }

    public Usuario(string nome, string email, string cpf, string senha, TipoUsuarioEnum role)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Email = email;
        Cpf = new Cpf(cpf);
        Senha = senha;
        Role = role;
    }

    public Usuario(string nome, string email, string cpf, string senha, int role)
    {
        Nome = nome;
        Email = email;
        this.cpf = cpf;
        Senha = senha;
        this.role = role;
    }
}

public enum TipoUsuarioEnum
{
    Doador = 1,
    GestorONG = 2
}