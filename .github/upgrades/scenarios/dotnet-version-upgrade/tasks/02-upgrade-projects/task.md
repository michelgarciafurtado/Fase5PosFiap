# 02-upgrade-projects: Atualizar projetos, pacotes e imports relacionados

Aplicar o downgrade coordenado em `ConexaoSolidaria.Aplicacao`, `ConexaoSolidaria.Dominio`, `ConexaoSolidaria.Infra` e `ConexaoSolidaria.WebApi`. Atualizar os `TargetFramework` para `net10.0`, alinhar as referências Microsoft da linha 11 para versões compatíveis da linha 10 e revisar os imports/usings relacionados à mudança. A avaliação não identificou APIs incompatíveis, mas a compilação deve confirmar eventuais diferenças de superfície entre .NET 11 e .NET 10.

## Pesquisa e execução

- Os quatro projetos têm `TargetFramework` definido localmente no `.csproj`; não há `Directory.Build.props` ou `Directory.Packages.props` centralizando essa propriedade ou os pacotes.
- Todos os projetos foram alterados de `net11.0` para `net10.0`.
- Pacotes Microsoft foram alinhados para `10.0.16`: ASP.NET Core, EF Core, EF Core Design, EF Core Relational, EF Core SQLite e Microsoft.Data.Sqlite.
- `System.IdentityModel.Tokens.Jwt` permaneceu em `8.25.0`, pois não é um pacote da linha do runtime .NET.
- A restauração revelou `Microsoft.Bcl.Cryptography` transitivo `10.0.2` com vulnerabilidade alta; foi fixado diretamente em `10.0.16` nos projetos Infra e WebApi.
- Não foram encontrados imports manuais relacionados ao TFM; `ImplicitUsings` permanece habilitado nos projetos aplicáveis.
- A compilação revelou e corrigiu a referência incorreta `_conexao.Camapanhas`, que deveria ser `_conexao.Campanhas`.
- Avisos de nulabilidade foram corrigidos nos retornos de consultas e nas propriedades obrigatórias dos DTOs.
- A compilação final da solução com `dotnet build .\ConexaoSolidaria.slnx` terminou com código 0 e sem erros/avisos.

**Done when**: Todos os projetos e referências de pacote usam versões compatíveis com .NET 10, os imports/usings necessários estão atualizados e a solução restaura sem conflitos.
