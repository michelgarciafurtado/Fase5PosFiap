using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record CadastrarDoacaoDto
{
    [Required(ErrorMessage = "Id da campanha não encontrado.")]
    public Guid CampanhaId { get; init; }
    [Required(ErrorMessage = "Id do doador não encontrado.")]
    public Guid DoadorId { get; init; }
    [Required(ErrorMessage = "Valor da doação não informado.")]
    public decimal ValorDoacao { get; init; }
    [Required(ErrorMessage = "Data da doação não informada.")]
    public DateTime DataDoacao { get; init; }
}
