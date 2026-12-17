using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Excecoes;
using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Dominio.Entidades;
using ConexaoSolidaria.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.UseCases;

public class UsuarioUseCase(IUsuarioRepository usuarioRepository, IServicoToken servicoToken, IServicoHashSenha servicoHashSenha) : IUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IServicoToken _servicoToken = servicoToken;
    private readonly IServicoHashSenha _servicoHashSenha = servicoHashSenha;

    public async Task<bool> CriarUsuarioAsync(NovoUsuarioDto novoUsuario)
    {
        if( await _usuarioRepository.ExisteCpfAsync(novoUsuario.Cpf))
        {
            throw new ConflitoException("CPF já cadastrado.");
        }
        if (await _usuarioRepository.ExisteEmailAsync(novoUsuario.Email))
        {
            throw new ConflitoException("Email já cadastrado.");
        }
        var senhaHash = _servicoHashSenha.GerarHash(novoUsuario.Senha); 
        Usuario usuario = new Usuario
        (
            novoUsuario.Nome,
                novoUsuario.Email,
            novoUsuario.Cpf,
                senhaHash,
            (TipoUsuarioEnum) novoUsuario.Role
        );
        var sucesso = await _usuarioRepository.CriarUsuarioAsync(usuario);
        return sucesso;
    }

    public async Task<UsuarioLogadoDto> LogarAsync(string cpf, string senha)
    {
        
        var usuario = await _usuarioRepository.ObterUsuarioAsync(cpf);
        if(usuario is null)
            throw new ValidacaoException("Dados de login inválidos.");
        
        var senhaValida = _servicoHashSenha.VerificarSenha(senha, usuario.Senha);
        if (!senhaValida)
            throw new ValidacaoException("Dados de login inválidos.");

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
