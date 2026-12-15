using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IServicoToken
{
    TokenDto GerarToken(Usuario usuario);
}
