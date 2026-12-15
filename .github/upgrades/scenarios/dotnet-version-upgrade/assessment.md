# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [src\ConexaoSolidaria.Aplicacao\ConexaoSolidaria.Aplicacao.csproj](#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj)
  - [src\ConexaoSolidaria.Dominio\ConexaoSolidaria.Dominio.csproj](#srcconexaosolidariadominioconexaosolidariadominiocsproj)
  - [src\ConexaoSolidaria.Infra\ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj)
  - [src\ConexaoSolidaria.WebApi\ConexaoSolidaria.WebApi.csproj](#srcconexaosolidariawebapiconexaosolidariawebapicsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 4 | 0 require upgrade |
| Total NuGet Packages | 8 | All compatible |
| Total Code Files | 31 |  |
| Total Code Files with Incidents | 0 |  |
| Total Lines of Code | 940 |  |
| Total Number of Issues | 0 |  |
| Estimated LOC to modify | 0+ | at least 0,0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [src\ConexaoSolidaria.Aplicacao\ConexaoSolidaria.Aplicacao.csproj](#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj) | net11.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [src\ConexaoSolidaria.Dominio\ConexaoSolidaria.Dominio.csproj](#srcconexaosolidariadominioconexaosolidariadominiocsproj) | net11.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [src\ConexaoSolidaria.Infra\ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj) | net11.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [src\ConexaoSolidaria.WebApi\ConexaoSolidaria.WebApi.csproj](#srcconexaosolidariawebapiconexaosolidariawebapicsproj) | net11.0 | ✅ None | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 8 | 100,0% |
| ⚠️ Incompatible | 0 | 0,0% |
| 🔄 Upgrade Recommended | 0 | 0,0% |
| ***Total NuGet Packages*** | ***8*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Microsoft.AspNetCore.Authentication.JwtBearer | 11.0.1 |  | [ConexaoSolidaria.WebApi.csproj](#srcconexaosolidariawebapiconexaosolidariawebapicsproj) | ✅Compatible |
| Microsoft.AspNetCore.OpenApi | 11.0.1 |  | [ConexaoSolidaria.WebApi.csproj](#srcconexaosolidariawebapiconexaosolidariawebapicsproj) | ✅Compatible |
| Microsoft.Data.Sqlite | 11.0.1 |  | [ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore | 11.0.1 |  | [ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Design | 11.0.1 |  | [ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj)<br/>[ConexaoSolidaria.WebApi.csproj](#srcconexaosolidariawebapiconexaosolidariawebapicsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Relational | 11.0.1 |  | [ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Sqlite | 11.0.1 |  | [ConexaoSolidaria.WebApi.csproj](#srcconexaosolidariawebapiconexaosolidariawebapicsproj) | ✅Compatible |
| System.IdentityModel.Tokens.Jwt | 8.25.0 |  | [ConexaoSolidaria.Infra.csproj](#srcconexaosolidariainfraconexaosolidariainfracsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;ConexaoSolidaria.Aplicacao.csproj</b><br/><small>net11.0</small>"]
    P2["<b>📦&nbsp;ConexaoSolidaria.Dominio.csproj</b><br/><small>net11.0</small>"]
    P3["<b>📦&nbsp;ConexaoSolidaria.Infra.csproj</b><br/><small>net11.0</small>"]
    P4["<b>📦&nbsp;ConexaoSolidaria.WebApi.csproj</b><br/><small>net11.0</small>"]
    P1 --> P2
    P3 --> P2
    P3 --> P1
    P4 --> P3
    P4 --> P1
    click P1 "#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj"
    click P2 "#srcconexaosolidariadominioconexaosolidariadominiocsproj"
    click P3 "#srcconexaosolidariainfraconexaosolidariainfracsproj"
    click P4 "#srcconexaosolidariawebapiconexaosolidariawebapicsproj"

```

## Project Details

<a id="srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj"></a>
### src\ConexaoSolidaria.Aplicacao\ConexaoSolidaria.Aplicacao.csproj

#### Project Info

- **Current Target Framework:** net11.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 10
- **Lines of Code**: 186
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P3["<b>📦&nbsp;ConexaoSolidaria.Infra.csproj</b><br/><small>net11.0</small>"]
        P4["<b>📦&nbsp;ConexaoSolidaria.WebApi.csproj</b><br/><small>net11.0</small>"]
        click P3 "#srcconexaosolidariainfraconexaosolidariainfracsproj"
        click P4 "#srcconexaosolidariawebapiconexaosolidariawebapicsproj"
    end
    subgraph current["ConexaoSolidaria.Aplicacao.csproj"]
        MAIN["<b>📦&nbsp;ConexaoSolidaria.Aplicacao.csproj</b><br/><small>net11.0</small>"]
        click MAIN "#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>📦&nbsp;ConexaoSolidaria.Dominio.csproj</b><br/><small>net11.0</small>"]
        click P2 "#srcconexaosolidariadominioconexaosolidariadominiocsproj"
    end
    P3 --> MAIN
    P4 --> MAIN
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="srcconexaosolidariadominioconexaosolidariadominiocsproj"></a>
### src\ConexaoSolidaria.Dominio\ConexaoSolidaria.Dominio.csproj

#### Project Info

- **Current Target Framework:** net11.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 2
- **Number of Files**: 10
- **Lines of Code**: 316
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;ConexaoSolidaria.Aplicacao.csproj</b><br/><small>net11.0</small>"]
        P3["<b>📦&nbsp;ConexaoSolidaria.Infra.csproj</b><br/><small>net11.0</small>"]
        click P1 "#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj"
        click P3 "#srcconexaosolidariainfraconexaosolidariainfracsproj"
    end
    subgraph current["ConexaoSolidaria.Dominio.csproj"]
        MAIN["<b>📦&nbsp;ConexaoSolidaria.Dominio.csproj</b><br/><small>net11.0</small>"]
        click MAIN "#srcconexaosolidariadominioconexaosolidariadominiocsproj"
    end
    P1 --> MAIN
    P3 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="srcconexaosolidariainfraconexaosolidariainfracsproj"></a>
### src\ConexaoSolidaria.Infra\ConexaoSolidaria.Infra.csproj

#### Project Info

- **Current Target Framework:** net11.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 9
- **Lines of Code**: 321
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P4["<b>📦&nbsp;ConexaoSolidaria.WebApi.csproj</b><br/><small>net11.0</small>"]
        click P4 "#srcconexaosolidariawebapiconexaosolidariawebapicsproj"
    end
    subgraph current["ConexaoSolidaria.Infra.csproj"]
        MAIN["<b>📦&nbsp;ConexaoSolidaria.Infra.csproj</b><br/><small>net11.0</small>"]
        click MAIN "#srcconexaosolidariainfraconexaosolidariainfracsproj"
    end
    subgraph downstream["Dependencies (2"]
        P2["<b>📦&nbsp;ConexaoSolidaria.Dominio.csproj</b><br/><small>net11.0</small>"]
        P1["<b>📦&nbsp;ConexaoSolidaria.Aplicacao.csproj</b><br/><small>net11.0</small>"]
        click P2 "#srcconexaosolidariadominioconexaosolidariadominiocsproj"
        click P1 "#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj"
    end
    P4 --> MAIN
    MAIN --> P2
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="srcconexaosolidariawebapiconexaosolidariawebapicsproj"></a>
### src\ConexaoSolidaria.WebApi\ConexaoSolidaria.WebApi.csproj

#### Project Info

- **Current Target Framework:** net11.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 3
- **Lines of Code**: 117
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["ConexaoSolidaria.WebApi.csproj"]
        MAIN["<b>📦&nbsp;ConexaoSolidaria.WebApi.csproj</b><br/><small>net11.0</small>"]
        click MAIN "#srcconexaosolidariawebapiconexaosolidariawebapicsproj"
    end
    subgraph downstream["Dependencies (2"]
        P3["<b>📦&nbsp;ConexaoSolidaria.Infra.csproj</b><br/><small>net11.0</small>"]
        P1["<b>📦&nbsp;ConexaoSolidaria.Aplicacao.csproj</b><br/><small>net11.0</small>"]
        click P3 "#srcconexaosolidariainfraconexaosolidariainfracsproj"
        click P1 "#srcconexaosolidariaaplicacaoconexaosolidariaaplicacaocsproj"
    end
    MAIN --> P3
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

