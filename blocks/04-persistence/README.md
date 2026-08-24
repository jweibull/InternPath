# Bloco 4 — Persistência e camadas

Etapas 13–15: SQL, Entity Framework Core, arquitetura em camadas.

Faça os exercícios de [SQL](../../docs/sql-fundamentos.md) **antes** de só operar o ORM.

## Camadas

```
Api            Controllers, middleware          → só fala com Application
Application    Services, DTOs, Options
Domain         Entities, interfaces, exceções
Infrastructure DbContext, repositórios, migrations
```

Sem MediatR, CQRS, Unit of Work extra. Repositórios chamam `SaveChangesAsync`.

## O que já está pronto

- EF Core 10 + **SQLite** (`internpath.db`)
- Relacionamento Project 1:N Document, `ON DELETE RESTRICT`
- Índice único em `Projects.Name`
- `AsNoTracking` nas listagens
- Migration `InitialCreate`
- Seed (Line A / Line B) na primeira execução
- Log SQL em Development (`Microsoft.EntityFrameworkCore.Database.Command`)

## Como rodar

```bash
cd blocks/04-persistence
dotnet run --project src/InternPath.Api --launch-profile http
```

Swagger: http://localhost:5089/swagger

Nova migration (depois do checkpoint de campo extra):

```bash
dotnet ef migrations add AddUpdatedAt --project src/InternPath.Infrastructure --startup-project src/InternPath.Api --output-dir Persistence/Migrations
```

## Checkpoints (PR)

1. Complete os `TODO` em [docs/sql/projects-documents.sql](../../docs/sql/projects-documents.sql).
2. Migration: acrescente `UpdatedAt` em `Project` (ou `HasMaxLength` extra) e aplique.
3. Query LINQ com filtro (ex.: documentos `Published`) e, no PR, o SQL gerado no log (`Include` ou `Where`).

## Critério de conclusão

Você explica PK/FK/JOIN no SQL cru **e** o que o `DbContext` faz com o mesmo modelo, sem precisar de Clean Architecture.
