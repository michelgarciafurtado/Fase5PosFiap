using ConexaoSolidaria.Dominio.Entidades;
using ConexaoSolidaria.Dominio.Interfaces;
using ConexaoSolidaria.Dominio.ObjetosValor;
using ConexaoSolidaria.Infra.Conexao;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Repositorios;

public class UsuarioRepository (AppDbConexao context): IUsuarioRepository
{
    private readonly AppDbConexao _context = context;

    public async Task<bool> CriarUsuarioAsync(Usuario usuario)
    {
        var sucesso = await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
        return sucesso != null;
    }

    public async Task<bool> ExisteCpfAsync(string cpf)
    {
        var cpfVo = new Cpf(cpf);
        var usuario = await _context.Usuarios.AnyAsync(u => u.Cpf == cpfVo);
        return usuario;
    }

    public async Task<bool> ExisteEmailAsync(string email)
    {
        var usuario = await _context.Usuarios.AnyAsync(u => u.Email == email);
        return usuario;
    }

    public async Task<Usuario> ObterUsuarioAsync(string cpf, string senha)
    {
        var cpfVo = new Cpf(cpf);
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Cpf == cpfVo && u.Senha == senha);
        return usuario ?? throw new KeyNotFoundException("Usuário não foi encontrado para as credenciais informadas.");
    }
}
