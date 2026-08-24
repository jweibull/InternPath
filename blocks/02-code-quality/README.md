# Bloco 2 — Qualidade e design

Etapas 5–7: Clean Code, SOLID, Dependency Injection no .NET.

O mesmo console do bloco 1, reorganizado: Generic Host, interfaces, serviços e repositórios in-memory.

## Cursos e guias

| # | Conteúdo |
| --- | --- |
| 5 | Dometrain — Writing Clean Code with C# |
| 6 | Dometrain — SOLID Principles for C# Developers |
| 7 | DI neste snapshot (`Program.cs`) |

## O que já está pronto

```
Program.cs                 composição (DI)
Application/               regras (ProjectService, DocumentService)
Abstractions/              IProjectService, I*Repository
Infrastructure/            InMemoryStore + repositórios
Domain/ + Exceptions/
```

Lifetimes no container:

| Registro | Lifetime | Por quê |
| --- | --- | --- |
| `InMemoryStore` | Singleton | Uma lista compartilhada no processo |
| Repositórios e serviços | Scoped | No ASP.NET Core o scope é o request; aqui criamos um scope por execução |

A CLI resolve `IProjectService` / `IDocumentService` — não `new InMemoryProjectRepository()`.

## Como rodar

```bash
cd blocks/02-code-quality
dotnet run --project src/InternPath -- list-projects
```

## Checkpoints (PR)

1. Kata: leia [kata/README.md](kata/README.md), liste 3 violações SOLID/Clean Code, refatore.
2. Code review: revise o PR de um colega (ou o próprio) com o checklist do kata.
3. DI: registre um `IClock` (`DateTimeOffset UtcNow`) e use-o em `ProjectService` no lugar de `DateTimeOffset.UtcNow` direto — Transient ou Singleton, justifique no PR.

## Critério de conclusão

Você explica a diferença entre Singleton e Scoped e consegue apontar SRP/DIP no kata sem olhar o gabarito em `src/`.
