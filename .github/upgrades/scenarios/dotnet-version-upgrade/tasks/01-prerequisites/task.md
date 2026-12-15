# 01-prerequisites: Validar SDK e configurações da solução

Validar a disponibilidade do SDK do .NET 10, verificar `global.json` caso exista e confirmar a configuração dos quatro projetos antes das alterações. O trabalho deve preservar a estrutura SDK-style e as referências entre Domínio, Aplicação, Infra e WebApi.

## Pesquisa realizada

- O SDK compatível com `net10.0` está instalado e foi validado pela ferramenta de SDK.
- Não foi encontrado `global.json` no repositório, portanto não há pinning global a ajustar.
- Os quatro projetos são SDK-style e usam `TargetFramework` singular com `net11.0`.
- `ConexaoSolidaria.Aplicacao` referencia `ConexaoSolidaria.Dominio`.
- `ConexaoSolidaria.Infra` referencia `Aplicacao` e `Dominio`.
- `ConexaoSolidaria.WebApi` referencia `Aplicacao` e `Infra`.
- Pacotes Microsoft na linha 11.0.1 estão concentrados em Infra e WebApi; `System.IdentityModel.Tokens.Jwt` está em 8.25.0.
- `ImplicitUsings` e `Nullable` estão habilitados; não foram encontrados imports manuais no arquivo de projeto que exijam alteração nesta etapa.

**Done when**: O SDK `net10.0` está disponível, não há configuração global incompatível e os projetos/ordem de dependências estão confirmados.
