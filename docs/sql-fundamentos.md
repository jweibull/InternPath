# SQL e bancos relacionais

Etapa 13. Faça os exercícios do script **antes** (ou junto) do curso de EF Core. O objetivo é enxergar tabelas, chaves e JOINs sem o ORM na frente.

Script: [sql/projects-documents.sql](sql/projects-documents.sql)

Pode rodar no [SQLite](https://sqlite.org) (`sqlite3 internpath.db < docs/sql/projects-documents.sql`) ou em qualquer cliente SQL.

## O que precisa sair daqui

| Conceito | No nosso domínio |
| --- | --- |
| Tabela | `Projects`, `Documents` |
| Primary key | `Projects.Id`, `Documents.Id` |
| Foreign key | `Documents.ProjectId` → `Projects.Id` |
| Constraint | `UNIQUE` no nome do projeto; `CHECK` no status |
| CRUD | `INSERT` / `SELECT` / `UPDATE` / `DELETE` |
| JOIN | documentos com o nome do projeto |
| Índice | busca por `ProjectId` (FK já costuma indexar) |
| Transação | apagar documentos e o projeto juntos — ou recusar o delete |

## Relação

```
Projects 1 ──< Documents
```

Um projeto tem muitos documentos. Um documento pertence a um projeto.

No bloco 4 o EF Core mapeia exatamente isso. No bloco 5 o Compose sobe PostgreSQL com o mesmo modelo.

## Checkpoint

No script, complete as queries marcadas com `TODO` e cole o resultado no PR do bloco 4:

1. Listar projetos com a quantidade de documentos
2. Listar documentos `Published` com o nome do projeto (JOIN)
3. Tentar inserir um documento com `ProjectId` inexistente e explicar o erro de FK
4. Explicar por que apagar um projeto com documentos deve ser recusado na aplicação (409), mesmo que o banco pudesse usar `ON DELETE CASCADE`
