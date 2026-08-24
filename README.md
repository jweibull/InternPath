# InternPath

Treinamento incremental de back-end em .NET 10 para estagiários. Um único domínio — gestão de projetos e documentos — evolui de um console em memória até uma API com EF Core, testes e Docker.

```
Git → C# → async → Clean Code → SOLID → DI → HTTP → API → OpenAPI →
Config → Logging → SQL → EF Core → camadas → Unit Tests → Test Doubles →
Integration Tests → Docker → Compose → Git/Code Review → Projeto final
```

Essa ordem evita dois erros comuns: ensinar arquitetura antes de programar, e ensinar o framework sem os fundamentos que explicam o comportamento dele.

## Como usar este repositório

1. Faça um **fork** (ou clone) e trabalhe em branches suas.
2. Siga o [currículo](docs/curriculum.md) na ordem. Cada etapa aponta para um curso Dometrain ou um guia complementar.
3. **Implemente primeiro.** As pastas em `blocks/` são o estado esperado ao *final* daquele bloco — use-as como referência se travar, não como atalho.
4. Entregue os checkpoints como **Pull Requests**, não como provas teóricas.
5. No [projeto final](final-project/README.md) reconstrua a API sozinho, sem copiar um bloco anterior.

## Domínio

```
Project     Id, Name, Description, CreatedAt
Document    Id, ProjectId, Filename, Status, CreatedAt
```

`Document.Status`: `Draft` | `Published`.

Regras de negócio (válidas em todos os blocos):

- Nome do projeto é obrigatório e único.
- Documento só existe se o projeto existir.
- Excluir um projeto que ainda tem documentos retorna **409 Conflict**.

## Blocos

| Bloco | Pasta | Etapas | O que você constrói |
| --- | --- | --- | --- |
| 1. Fundamentos | [blocks/01-fundamentals](blocks/01-fundamentals) | 1–4 | Console C# com o domínio em memória |
| 2. Qualidade e design | [blocks/02-code-quality](blocks/02-code-quality) | 5–7 | O mesmo app, com Clean Code, SOLID e DI |
| 3. Web | [blocks/03-web-api](blocks/03-web-api) | 8–12 | API ASP.NET Core ainda em memória |
| 4. Persistência | [blocks/04-persistence](blocks/04-persistence) | 13–15 | SQL, EF Core, arquitetura em camadas |
| 5. Testes e entrega | [blocks/05-testing-docker](blocks/05-testing-docker) | 16–21 | Testes, Docker Compose, fluxo de PR |
| Projeto final | [final-project](final-project) | 22 | Spec only — você implementa do zero |

## Sequência completa (22 etapas)

| # | Conteúdo | Tipo |
| --- | --- | --- |
| 1 | Git básico | Complementar — [docs/git-basico.md](docs/git-basico.md) |
| 2 | Getting Started: C# | Dometrain |
| 3 | Deep Dive: C# | Dometrain |
| 4 | async/await e CancellationToken | Complementar (no bloco 1) |
| 5 | Writing Clean Code with C# | Dometrain |
| 6 | SOLID Principles for C# Developers | Dometrain |
| 7 | Dependency Injection no .NET | Complementar (no bloco 2) |
| 8 | Fundamentos de HTTP e REST | Complementar — [docs/http-rest.md](docs/http-rest.md) |
| 9 | REST APIs in .NET | Dometrain |
| 10 | Swagger / OpenAPI | Complementar (no bloco 3) |
| 11 | Configuration e environments | Complementar (no bloco 3) |
| 12 | Logging e tratamento de exceções | Complementar (no bloco 3) |
| 13 | SQL e bancos relacionais | Complementar — [docs/sql-fundamentos.md](docs/sql-fundamentos.md) |
| 14 | Entity Framework Core in .NET | Dometrain |
| 15 | Arquitetura em camadas | Complementar (no bloco 4) |
| 16 | Unit Testing for C# Developers | Dometrain |
| 17 | Mocks, stubs e test doubles | Complementar (no bloco 5) |
| 18 | Integration Testing in ASP.NET Core | Dometrain |
| 19 | Docker básico | Complementar (no bloco 5) |
| 20 | Docker Compose | Complementar (no bloco 5) |
| 21 | Git — fluxo de equipe e Code Review | Complementar — [docs/git-equipe.md](docs/git-equipe.md) |
| 22 | Projeto final de back-end | Prático — [final-project](final-project) |

Detalhes, objetivos e critérios de cada etapa: [docs/curriculum.md](docs/curriculum.md).

## Critério de saída do back-end

Ao final, o estagiário deve conseguir receber sozinho uma tarefa do tipo:

> Criar `POST /projects/{id}/documents`, validar os dados, persistir com EF Core, devolver o status HTTP correto e escrever testes unitários e de integração.

Se ele faz isso entendendo o que escreveu, a base está boa para seguir para o front-end com a mesma abordagem incremental.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git
- Docker Desktop (a partir do bloco 5)
- Editor: Visual Studio 2022, Rider ou VS Code / Cursor
