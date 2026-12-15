# Downgrade para .NET 10 Plan

## Overview

**Target**: Downgrade os quatro projetos da solução de `net11.0` para `net10.0`, alinhando pacotes e imports/usings relacionados.
**Scope**: 4 projetos SDK-style, 31 arquivos de código e 8 referências NuGet, conforme a avaliação.

## Tasks

### 01-prerequisites: Validar SDK e configurações da solução

Validar a disponibilidade do SDK do .NET 10, verificar `global.json` caso exista e confirmar a configuração dos quatro projetos antes das alterações. O trabalho deve preservar a estrutura SDK-style e as referências entre Domínio, Aplicação, Infra e WebApi.

**Done when**: O SDK `net10.0` está disponível, não há configuração global incompatível e os projetos/ordem de dependências estão confirmados.

---

### 02-upgrade-projects: Atualizar projetos, pacotes e imports relacionados

Aplicar o downgrade coordenado em `ConexaoSolidaria.Aplicacao`, `ConexaoSolidaria.Dominio`, `ConexaoSolidaria.Infra` e `ConexaoSolidaria.WebApi`. Atualizar os `TargetFramework` para `net10.0`, alinhar as referências Microsoft da linha 11 para versões compatíveis da linha 10 e revisar os imports/usings relacionados à mudança. A avaliação não identificou APIs incompatíveis, mas a compilação deve confirmar eventuais diferenças de superfície entre .NET 11 e .NET 10.

**Done when**: Todos os projetos e referências de pacote usam versões compatíveis com .NET 10, os imports/usings necessários estão atualizados e a solução restaura sem conflitos.

---

### 03-solution-validation: Compilar e testar a solução completa

Executar a compilação completa da solução após a atualização, tratar todos os erros e avisos nos projetos modificados e executar os testes disponíveis. Confirmar também que não restaram referências a `net11.0` ou pacotes Microsoft 11.x nos projetos relacionados.

**Done when**: A solução compila sem erros ou avisos, os testes passam e a inspeção final confirma o uso consistente de `net10.0` e dependências compatíveis.
