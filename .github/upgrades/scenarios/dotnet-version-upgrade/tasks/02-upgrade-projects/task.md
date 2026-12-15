# 02-upgrade-projects: Atualizar projetos, pacotes e imports relacionados

Aplicar o downgrade coordenado em `ConexaoSolidaria.Aplicacao`, `ConexaoSolidaria.Dominio`, `ConexaoSolidaria.Infra` e `ConexaoSolidaria.WebApi`. Atualizar os `TargetFramework` para `net10.0`, alinhar as referências Microsoft da linha 11 para versões compatíveis da linha 10 e revisar os imports/usings relacionados à mudança. A avaliação não identificou APIs incompatíveis, mas a compilação deve confirmar eventuais diferenças de superfície entre .NET 11 e .NET 10.

**Done when**: Todos os projetos e referências de pacote usam versões compatíveis com .NET 10, os imports/usings necessários estão atualizados e a solução restaura sem conflitos.
