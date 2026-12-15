# Downgrade para .NET 10 Progress

## Overview

Downgrade coordenado dos quatro projetos da solução de `net11.0` para `net10.0`, com alinhamento dos pacotes NuGet e atualização dos imports/usings relacionados. A estratégia All-at-Once mantém a alteração consistente entre as camadas e valida a solução completa ao final.

**Progress**: 2/3 tasks complete <progress value="67" max="100"></progress> 67%

## Tasks

- ✅ 01-prerequisites: Validar SDK e configurações da solução ([Content](tasks/01-prerequisites/task.md), [Progress](tasks/01-prerequisites/progress-details.md))
- ✅ 02-upgrade-projects: Atualizar projetos, pacotes e imports relacionados ([Content](tasks/02-upgrade-projects/task.md), [Progress](tasks/02-upgrade-projects/progress-details.md))
- 🔄 03-solution-validation: Compilar e testar a solução completa ([Content](tasks/03-solution-validation/task.md))
