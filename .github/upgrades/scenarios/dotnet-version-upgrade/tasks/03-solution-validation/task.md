# 03-solution-validation: Compilar e testar a solução completa

Executar a compilação completa da solução após a atualização, tratar todos os erros e avisos nos projetos modificados e executar os testes disponíveis. Confirmar também que não restaram referências a `net11.0` ou pacotes Microsoft 11.x nos projetos relacionados.

## Pesquisa e validação planejada

- A solução contém quatro projetos SDK-style e nenhum projeto de testes separado foi detectado.
- A validação deve usar `dotnet build .\ConexaoSolidaria.slnx` com restore implícito e `dotnet test .\ConexaoSolidaria.slnx --no-build`.
- A inspeção final será feita nos arquivos `.csproj`, `.props` e `.targets`, excluindo artefatos `obj`/`bin`, procurando `net11.0`, pacotes Microsoft `11.x` e a dependência vulnerável `Microsoft.Bcl.Cryptography` `10.0.2`.

**Done when**: A solução compila sem erros ou avisos, os testes passam e a inspeção final confirma o uso consistente de `net10.0` e dependências compatíveis.
