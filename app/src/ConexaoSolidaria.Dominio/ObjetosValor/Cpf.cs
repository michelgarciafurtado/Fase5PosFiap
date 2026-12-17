using ConexaoSolidaria.Dominio.Excecoes;
using ConexaoSolidaria.Dominio.Validacoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.ObjetosValor;

public sealed record Cpf
{
    public string Numero { get; }

    public Cpf(string numero)
    {
        var cpfNormalizado = numero
          .Replace(".", "")
          .Replace("-", "")
          .Trim();

        if (!ValidadorDocumentos.ValidarCpf(cpfNormalizado))
        {
            throw new RegraNegocioException($"CPF inválido: {numero}");
        }
        Numero = cpfNormalizado;
    }

    public string Formatado()
    {
        return Convert.ToUInt64(Numero).ToString(@"000\.000\.000\-00");
    }
}
