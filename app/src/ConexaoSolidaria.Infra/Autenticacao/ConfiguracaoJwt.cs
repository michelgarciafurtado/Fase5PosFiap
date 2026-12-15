using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Autenticacao;

public sealed class ConfiguracaoJwt
{
    public const string Secao = "Jwt";

    public string Chave { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiracaoEmMinutos { get; init; } = 60;
}
