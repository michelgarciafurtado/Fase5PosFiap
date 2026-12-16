using ConexaoSolidaria.Dominio.Agregados;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record AtualizarCampanhaDto(
    string Titulo,
    string Descricao,
    DateTime DataInicio,
    DateTime DataFim,
    decimal MetaFinanceira,
    StatusCampanhaEnum StatusCampanha
);
