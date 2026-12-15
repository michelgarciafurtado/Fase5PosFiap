using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record TokenDto(
    string Token,
    DateTimeOffset ExpiraEm
);
