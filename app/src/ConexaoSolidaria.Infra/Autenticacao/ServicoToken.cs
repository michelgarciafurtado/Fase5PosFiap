using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Dominio.Entidades;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ConexaoSolidaria.Infra.Autenticacao;

public sealed class ServicoToken : IServicoToken
{
    private readonly ConfiguracaoJwt _configuracao;

    public ServicoToken(IOptions<ConfiguracaoJwt> configuracao)
    {
        _configuracao = configuracao.Value;
    }


    public TokenDto GerarToken(Usuario usuario)
    {
        var Agora = DateTimeOffset.UtcNow;

        var ExpiraEm = Agora.AddMinutes(_configuracao.ExpiracaoEmMinutos);

        var Claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Role.ToString())
        };

        var chave = new SymmetricSecurityKey(Convert.FromBase64String(_configuracao.Key));

        var token = new JwtSecurityToken(


            issuer: _configuracao.Issuer,
            audience: _configuracao.Audience,
            claims: Claims,
            notBefore: Agora.UtcDateTime,
            expires: ExpiraEm.UtcDateTime,
            signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        );
        return new TokenDto (new JwtSecurityTokenHandler().WriteToken(token), ExpiraEm );
    }
}
