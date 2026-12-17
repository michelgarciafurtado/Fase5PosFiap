using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Excecoes;

public class RegraNegocioException:Exception
{
    public RegraNegocioException(string menssagem) : base(menssagem) { }
   
}
