using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Validacoes;

public static class ValidadorDocumentos
{
    public static bool ValidarCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        // Extrai apenas os dígitos sem alocar novas strings
        Span<int> digitos = stackalloc int[11];
        int count = 0;

        foreach (char c in cpf)
        {
            if (char.IsDigit(c))
            {
                if (count == 11)
                    return false; // Mais de 11 dígitos

                digitos[count++] = c - '0';
            }
        }

        if (count != 11)
            return false;

        // Rejeita sequências conhecidas como inválidas (ex: 111.111.111-11)
        bool todosIguais = true;
        for (int i = 1; i < 11; i++)
        {
            if (digitos[i] != digitos[0])
            {
                todosIguais = false;
                break;
            }
        }

        if (todosIguais)
            return false;

        // Cálculo do 1º dígito verificador
        int soma = 0;
        for (int i = 0; i < 9; i++)
            soma += digitos[i] * (10 - i);

        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;

        if (digitos[9] != digito1)
            return false;

        // Cálculo do 2º dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += digitos[i] * (11 - i);

        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;

        return digitos[10] == digito2;
    }
}
