using ConexaoSolidaria.Aplicacao.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IUsuarioUseCase
{
    Task<bool> CriarUsuarioAsync(NovoUsuarioDto novoUsuario);
    Task<UsuarioLogadoDto> LogarAsync(string cpf, string senha);
}
