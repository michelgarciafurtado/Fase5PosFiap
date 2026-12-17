using ConexaoSolidaria.Dominio.Excecoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Validacoes;

public class ValidaCampanha
{
    public static void ValidarDatas(DateTime dataInicio, DateTime dataFim)
    {
        if (dataInicio >= dataFim)
        {
            throw new RegraNegocioException("A data de início deve ser anterior à data de fim.");
        }
    }

    public static void ValidarMetaFinanceira(decimal metaFinanceira)
    {
        if (metaFinanceira <= 0)
        {
            throw new RegraNegocioException("A meta financeira deve ser um valor positivo.");
        }
    }
}
