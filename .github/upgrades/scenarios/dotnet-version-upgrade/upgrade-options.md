# Upgrade Options — ConexaoSolidaria

Assessment: 4 projetos SDK-style em net11.0, dependência de até 3 camadas e sem incompatibilidades de API detectadas.

## Strategy

### Upgrade Strategy
A solução é pequena e o downgrade é mecânico, com atualização coordenada dos projetos e pacotes.

| Value | Description |
|-------|-------------|
| **All-at-Once** (selected) | Atualiza todos os projetos simultaneamente em uma única operação atômica. |
| Top-Down | Atualiza as aplicações primeiro e consolida bibliotecas compartilhadas posteriormente. |

