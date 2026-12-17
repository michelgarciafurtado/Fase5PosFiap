using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Excecoes;

public sealed class NaoEncontradoException (string Menssagem):Exception(Menssagem)
{

}
