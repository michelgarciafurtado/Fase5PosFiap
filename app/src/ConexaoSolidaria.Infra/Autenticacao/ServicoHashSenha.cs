using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Autenticacao;

public class ServicoHashSenha : IServicoHashSenha
{
    private readonly PasswordHasher<object> _passwordHasher = new();
    public string GerarHash(string senha)
    {
        return _passwordHasher.HashPassword(null, senha);
    }

    public bool VerificarSenha(string senha, string hash)
    {
        return _passwordHasher.VerifyHashedPassword(null, hash, senha) == PasswordVerificationResult.Success;
    }
}
