using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Excecoes;

public sealed class ConflitoException (string Menssagem):Exception(Menssagem)
{
}
