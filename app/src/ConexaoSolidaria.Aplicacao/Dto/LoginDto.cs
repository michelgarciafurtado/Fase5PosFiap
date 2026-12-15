using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record LoginDto(
    [Required] string Cpf,
    [Required] string Senha
);
