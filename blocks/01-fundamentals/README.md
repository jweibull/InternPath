# Bloco 1 — Fundamentos

Etapas 1–4: Git básico, Getting Started: C#, Deep Dive: C#, async/await e `CancellationToken`.

Snapshot: console .NET 10 com o domínio **Project / Document** em memória. Este é o estado esperado *ao final* do bloco.

## Cursos e guias

| # | Conteúdo |
| --- | --- |
| 1 | [Git básico](../../docs/git-basico.md) |
| 2 | Dometrain — Getting Started: C# |
| 3 | Dometrain — Deep Dive: C# |
| 4 | async/await e `CancellationToken` (este projeto) |

## O que já está pronto

- Records `Project` e `Document` com `required`
- `List<T>` + LINQ, collection expressions, pattern matching nos argumentos da CLI
- Exceções de domínio (`ProjectNotFound`, nome duplicado, projeto com documentos)
- Métodos `async` com `CancellationToken` mesmo no in-memory
- `Ctrl+C` cancela via `CancellationTokenSource`

## Como rodar

```bash
cd blocks/01-fundamentals
dotnet run --project src/InternPath -- list-projects
dotnet run --project src/InternPath -- add-project "Warehouse" "North site"
dotnet run --project src/InternPath -- list-documents 11111111-1111-1111-1111-111111111111
dotnet run --project src/InternPath -- add-document 11111111-1111-1111-1111-111111111111 specs.pdf
```

Dados seed: projetos `Line A` e `Line B`. A memória zera a cada execução.

## Checkpoints (entregar em PR)

1. **Git:** branch `block-01`, commit, Pull Request — [git-basico.md](../../docs/git-basico.md).
2. **Feature:** implemente `archive-project <id>` (novo campo ou lista de arquivados; `list-projects` não mostra arquivados).
3. **Bug:** `find-project "line a"` não encontra `Line A`. Corrija a comparação.
4. **PR:** descreva o que mudou e como reproduzir o `find-project` depois do fix.

## Critério de conclusão

Você consegue acrescentar um comando na CLI (por exemplo `list-documents` filtrado por status) sem copiar um tutorial inteiro, e explica o papel do `CancellationToken` mesmo sem I/O real.
