using ConexaoSolidaria.Dominio.Agregados;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public class CampanhaDoacoesDto
{
    public Guid Id { get; init; }
    public string Titulo { get; init; }
    public string Descricao { get; init; }
    public DateTime DataInicio { get; init; }
    public DateTime DataFim { get; init; }
    public decimal MetaFinanceira { get; init; }
    public decimal ValorArrecadado { get; init; }
    public string StatusCampanha { get; init; }
    public List<DoacaoDto> Doacoes { get; init; } = new List<DoacaoDto>();
}
