using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public class DoacaoDto
{
    public Guid CampanhaId { get; init; }
    public Guid DoadorId { get; init; }
    public decimal Valor { get; init; }
    public DateTime DataDoacao { get; init; } = DateTime.Today;
}
