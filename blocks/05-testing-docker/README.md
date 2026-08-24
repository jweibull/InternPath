# Bloco 5 — Testes, Docker e equipe

Etapas 16–21: unit tests, test doubles, integration tests, Docker, Compose, Git de equipe.

Mesma API em camadas do bloco 4, agora com testes e um ambiente Compose (API + PostgreSQL).

## Cursos e guias

| # | Conteúdo |
| --- | --- |
| 16 | Dometrain — Unit Testing for C# Developers |
| 17 | [Test doubles](../../docs/test-doubles.md) |
| 18 | Dometrain — Integration Testing in ASP.NET Core |
| 19–20 | `Dockerfile` + `docker-compose.yml` abaixo |
| 21 | [Git de equipe](../../docs/git-equipe.md) |

## Como rodar testes (sem Docker)

```bash
cd blocks/05-testing-docker
dotnet test
```

- Unitários usam **fakes** in-memory (e um teste Moq mostrando quando *não* chamar `RemoveAsync`).
- Integração usa `WebApplicationFactory` + **SQLite em arquivo temporário**.

## Docker

```bash
docker compose up --build
```

API: http://localhost:8080/swagger  
Postgres: `localhost:5432` (user/password/db `internpath`).

Connection string e provider vêm de variáveis de ambiente (`Database__Provider`, `ConnectionStrings__InternPath`). Senha só no Compose, nunca commitada em outro lugar.

SQLite continua o default em `appsettings.json` para `dotnet run` local.

## Checkpoints (PR)

1. Escreva **três testes**: dois de unidade (regra de negócio) e um de integração em `POST /projects/{id}/documents`.
2. Bug: quebre de propósito a regra de 409, veja o teste vermelho, corrija — teste primeiro.
3. PR no estilo [git-equipe.md](../../docs/git-equipe.md) com `dotnet test` verde e, se possível, evidência de `docker compose up`.

## Critério de conclusão

Você recebe `POST /projects/{id}/documents` como tarefa: valida, persiste, status HTTP certos, unit + integration, e explica o que o teste cobre.
