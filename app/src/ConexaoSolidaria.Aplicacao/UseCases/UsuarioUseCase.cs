using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Dominio.Entidades;
using ConexaoSolidaria.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.UseCases;

public class UsuarioUseCase(IUsuarioRepository usuarioRepository, IServicoToken servicoToken) : IUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IServicoToken _servicoToken = servicoToken;

    public async Task<bool> CriarUsuarioAsync(NovoUsuarioDto novoUsuario)
    {
        if( await _usuarioRepository.ExisteCpfAsync(novoUsuario.Cpf))
        {
            throw new Exception("CPF já cadastrado.");
        }
        if (await _usuarioRepository.ExisteEmailAsync(novoUsuario.Email))
        {
            throw new Exception("Email já cadastrado.");
        }
        Usuario usuario = new Usuario
        (
            novoUsuario.Nome,
                novoUsuario.Email,
            novoUsuario.Cpf,
                novoUsuario.Senha,
            (TipoUsuarioEnum) novoUsuario.Role
        );
        var sucesso = await _usuarioRepository.CriarUsuarioAsync(usuario);
        return sucesso;
    }

    public async Task<UsuarioLogadoDto> LogarAsync(string cpf, string senha)
    {
        var usuario = await _usuarioRepository.ObterUsuarioAsync(cpf, senha);
        if(usuario is null)
        {
            throw new Exception("Dados de login inválidos.");
        }

        var token = _servicoToken.GerarToken(usuario);
        UsuarioLogadoDto usuarioLogado = new UsuarioLogadoDto
        (
            usuario.Id,
            usuario.Nome,
            token.Token,
            usuario.Role.ToString(),
            token.ExpiraEm
        );
        return usuarioLogado;
    }
}
