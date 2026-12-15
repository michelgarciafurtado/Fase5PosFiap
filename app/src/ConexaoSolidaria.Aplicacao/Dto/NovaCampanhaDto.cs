using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record NovaCampanhaDto
{
    [Required(ErrorMessage = "O título da campanha é obrigatório.")]
    public required string Titulo { get; set; }
    [Required(ErrorMessage = "A descrição da campanha é obrigatória.")]
    public required string Descricao { get; set; }
    [Required(ErrorMessage = "A data de início da campanha é obrigatória.")]
    public DateTime DataInicio { get; set; }
    [Required(ErrorMessage = "A data de fim da campanha é obrigatória.")]
    public DateTime DataFim { get; set; }
    [Required(ErrorMessage = "A meta financeira da campanha é obrigatória.")]
    [Range(
        typeof(decimal),
        "0.01",
        "79228162514264337593543950335",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "A meta financeira deve ser maior que zero.")]
    public decimal MetaFinanceira { get; set; }
}
