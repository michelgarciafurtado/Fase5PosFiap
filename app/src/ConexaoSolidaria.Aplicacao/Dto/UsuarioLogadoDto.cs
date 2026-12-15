using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Dto;

public sealed record UsuarioLogadoDto
(
    Guid UsuarioId,
    string Nome,
    string Token,
    string Role,
    DateTimeOffset ExpiraEm
    );
