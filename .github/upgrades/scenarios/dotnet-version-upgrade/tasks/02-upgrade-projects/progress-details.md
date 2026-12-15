# Progresso — 02-upgrade-projects

## Alterações

- Atualizados os quatro `.csproj` de `net11.0` para `net10.0`.
- Atualizadas as referências Microsoft para `10.0.16`.
- Adicionado pin direto de `Microsoft.Bcl.Cryptography` `10.0.16` para evitar a versão transitiva vulnerável `10.0.2`.
- Mantido `System.IdentityModel.Tokens.Jwt` em `8.25.0`.
- Corrigida a propriedade incorreta `_conexao.Camapanhas` para `_conexao.Campanhas`.
- Corrigidos avisos de nulabilidade em repositórios e DTOs.
- Nenhuma alteração adicional de imports/usings foi necessária; os imports existentes continuam válidos com `net10.0`.

## Validação

- `dotnet build .\ConexaoSolidaria.slnx -v:minimal`: aprovado, código de saída 0, sem erros ou avisos.
- Nenhuma referência remanescente a `net11.0`, pacotes Microsoft `11.0.1` ou `Microsoft.Bcl.Cryptography` `10.0.2` nos arquivos de projeto.
- `dotnet test .\ConexaoSolidaria.slnx --no-build -v:minimal`: aprovado; a solução não contém projetos de teste detectados.
