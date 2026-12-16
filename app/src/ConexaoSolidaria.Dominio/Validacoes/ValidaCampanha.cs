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
            throw new ArgumentException("A data de início deve ser anterior à data de fim.");
        }
        if(dataInicio < DateTime.Today)
        {
            throw new ArgumentException("A data de início não pode ser no passado.");
        }
    }

    public static void ValidarMetaFinanceira(decimal metaFinanceira)
    {
        if (metaFinanceira <= 0)
        {
            throw new ArgumentException("A meta financeira deve ser um valor positivo.");
        }
    }
}
