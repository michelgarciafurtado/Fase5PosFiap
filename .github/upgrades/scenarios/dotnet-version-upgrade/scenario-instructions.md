# Downgrade para .NET 10

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **Scope**: Todos os projetos da solução e seus imports/usings relacionados

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)

## Upgrade Options
**Source**: .github/upgrades/scenarios/dotnet-version-upgrade/upgrade-options.md

### Strategy
- Upgrade Strategy: All-at-Once

## Strategy
**Selected**: All-at-Once
**Rationale**: Quatro projetos SDK-style modernos, dependência de até três camadas e nenhuma incompatibilidade de API identificada.

### Execution Constraints
- Atualizar todos os projetos em uma única operação coordenada.
- Alterar os TFMs, referências de pacotes e imports/usings necessários antes da validação.
- Restaurar dependências e executar uma compilação completa da solução.
- Corrigir todos os erros e avisos introduzidos ou existentes nos projetos modificados.
- Executar os testes após a atualização atômica.
