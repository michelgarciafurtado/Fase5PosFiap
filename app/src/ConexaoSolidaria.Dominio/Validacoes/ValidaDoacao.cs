using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Validacoes;

public static class ValidaDoacao
{
    public static void ValidarValor(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("O valor da doação deve ser positivo.");
        }
    }
}
