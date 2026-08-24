# Currículo — back-end .NET 10

22 etapas em 5 blocos. Cursos Dometrain intercalados com conteúdos complementares na ordem em que passam a fazer sentido na prática.

Todos os exercícios giram em torno do mesmo domínio: **Project** e **Document**.

---

## Bloco 1 — Fundamentos de desenvolvimento

Ao final: criar uma aplicação C# pequena sem depender continuamente de exemplos prontos.

### 1. Git básico (complementar)

Guia: [git-basico.md](git-basico.md)

Objetivo: clone, pull, push, commit, branch, merge, `.gitignore` e conflitos simples.

Checkpoint: fork/clone deste repositório, branch `block-01`, primeiro commit, Pull Request.

### 2. Getting Started: C# (Dometrain)

Objetivo: tipos, classes, métodos, coleções, exceções e LINQ.

Na prática: modelar `Project` e `Document` e guardar em `List<T>` em memória.

### 3. Deep Dive: C# (Dometrain)

Objetivo: consolidar recursos modernos da linguagem.

Na prática: records, `required`, collection expressions, pattern matching — o snapshot do bloco 1 já usa esses recursos como destino.

### 4. async/await e CancellationToken (complementar)

Objetivo: tarefas, cancelamento e a assinatura correta de I/O.

Na prática: mesmo o armazenamento em memória expõe `Task` + `CancellationToken`, para o hábito existir antes da API e do EF Core.

Snapshot de referência: [blocks/01-fundamentals](../blocks/01-fundamentals).

---

## Bloco 2 — Qualidade e design de código

Aqui já vale code review das tarefas dos próprios estagiários.

### 5. Writing Clean Code with C# (Dometrain)

Objetivo: legibilidade, coesão, nomes, organização e manutenção.

### 6. SOLID Principles for C# Developers (Dometrain)

Objetivo: responsabilidades, abstrações, interfaces e desenho orientado a objetos.

Na prática: um kata funcional porém mal estruturado para refatorar.

### 7. Dependency Injection no .NET (complementar)

Objetivo: DI, lifetimes (`Singleton`, `Scoped`, `Transient`) e composição da aplicação.

Na prática: Generic Host (`Microsoft.Extensions.Hosting`) no console, *antes* do ASP.NET Core.

Snapshot de referência: [blocks/02-code-quality](../blocks/02-code-quality).

---

## Bloco 3 — Desenvolvimento web com .NET

Ao final: implementar uma API sem banco, com contrato visível no Swagger.

### 8. Fundamentos de HTTP e REST (complementar)

Guia: [http-rest.md](http-rest.md)

Objetivo: request/response, verbos, status codes, headers, JSON, query/path, idempotência, autenticação vs autorização, recurso REST.

### 9. REST APIs in .NET (Dometrain)

Objetivo: controllers, rotas, DTOs, validação e a API real.

### 10. Swagger / OpenAPI (complementar)

Objetivo: inspecionar e testar o contrato da API.

### 11. Configuration e environments (complementar)

Objetivo: `appsettings.json`, `appsettings.Development.json`, variáveis de ambiente, secrets, Options Pattern.

### 12. Logging e tratamento de exceções (complementar)

Objetivo: `ILogger` estruturado, middleware, `ProblemDetails`.

Snapshot de referência: [blocks/03-web-api](../blocks/03-web-api).

---

## Bloco 4 — Persistência e arquitetura

SQL vem *antes* (ou junto) do EF Core para o estagiário não aprender só a operar o ORM.

### 13. SQL e bancos relacionais (complementar)

Guia: [sql-fundamentos.md](sql-fundamentos.md) e script [sql/projects-documents.sql](sql/projects-documents.sql)

Objetivo: tabelas, PK/FK, SELECT/INSERT/UPDATE/DELETE, JOIN, índices, transações, constraints.

### 14. Entity Framework Core in .NET (Dometrain)

Objetivo: entidades, `DbContext`, `DbSet`, relacionamentos, LINQ to Entities, tracking, migrations, loading.

### 15. Arquitetura em camadas (complementar)

Separação simples, sem Clean Architecture / CQRS / MediatR / Unit of Work:

```
Api            Controllers, Middleware
Application    Services, DTOs
Domain         Entities, Interfaces
Infrastructure Persistence, Repositories
```

A API só fala com Application. Infrastructure implementa as interfaces do Domain.

Snapshot de referência: [blocks/04-persistence](../blocks/04-persistence).

---

## Bloco 5 — Testes, execução e trabalho em equipe

### 16. Unit Testing for C# Developers (Dometrain)

Objetivo: testar regras de negócio e componentes isolados (xUnit).

### 17. Mocks, stubs e test doubles (complementar)

Objetivo: quando isolar dependências e quando não fazê-lo. Preferir fakes in-memory para repositórios; mock só de colaborador caro/externo.

### 18. Integration Testing in ASP.NET Core (Dometrain)

Objetivo: `WebApplicationFactory`, endpoints, banco de teste.

### 19. Docker básico (complementar)

Objetivo: imagem, container, Dockerfile, porta, variável de ambiente, volume, network.

### 20. Docker Compose (complementar)

Objetivo: `docker compose up` sobe API + PostgreSQL.

### 21. Git — fluxo de equipe e Code Review (complementar)

Guia: [git-equipe.md](git-equipe.md)

Objetivo: feature branches, PRs, review, squash, rebase, conflitos, mensagens de commit.

Snapshot de referência: [blocks/05-testing-docker](../blocks/05-testing-docker).

---

## Projeto final

### 22. API completa (prático)

Especificação: [final-project/README.md](../final-project/README.md)

Sem código de referência. Critério de saída: implementar `POST /projects/{id}/documents` com validação, persistência, status HTTP corretos e testes unitários + de integração, entendendo o que escreveu.
