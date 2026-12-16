using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IServicoHashSenha
{
    string GerarHash(string senha);

    bool VerificarSenha(string senha, string hash);
}
