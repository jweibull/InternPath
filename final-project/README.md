# Projeto final — API de projetos e documentos

Etapa 22. Sem código de referência nesta pasta. Reconstrua a API sozinho (pode consultar os blocos como estudo, não como copiar-e-colar no dia da avaliação).

## Domínio

```
Project
 ├── Id
 ├── Name
 ├── Description
 └── CreatedAt

Document
 ├── Id
 ├── ProjectId
 ├── Filename
 ├── Status          Draft | Published
 └── CreatedAt
```

Regras:

- Nome do projeto obrigatório e **único**
- Documento só existe se o projeto existir
- `DELETE /projects/{id}` com documentos restantes → **409 Conflict** (não cascade silencioso)

## Contrato mínimo

```
GET    /projects
GET    /projects/{id}
POST   /projects
PUT    /projects/{id}
DELETE /projects/{id}

GET    /projects/{id}/documents
POST   /projects/{id}/documents
DELETE /documents/{id}
```

Status HTTP: 200, 201 (`Location` no POST), 204, 400, 404, 409. Corpo de erro em `ProblemDetails`.

## Checklist técnico

- [ ] ASP.NET Core (.NET 10), controllers
- [ ] Entity Framework Core + banco relacional (SQLite local e/ou PostgreSQL no Compose)
- [ ] Migrations
- [ ] Dependency Injection (serviços e repositórios)
- [ ] Configuração por ambiente (`appsettings`, env vars, Options Pattern)
- [ ] Logging estruturado (`ILogger`)
- [ ] Tratamento global de exceções
- [ ] Validação de entrada
- [ ] Swagger / OpenAPI
- [ ] Arquitetura em camadas simples (Api / Application / Domain / Infrastructure)
- [ ] Testes unitários das regras de negócio
- [ ] Testes de integração dos endpoints (incluindo o POST de documentos)
- [ ] Docker + Docker Compose (API + banco)
- [ ] Git: feature branch + Pull Request no estilo de [git-equipe.md](../docs/git-equipe.md)

Não é obrigatório: JWT, Minimal APIs, MediatR, CQRS, Clean Architecture, Repository+UoW extra.

## Critério de saída

Receba esta tarefa e faça **entendendo** o que escreveu:

> Criar `POST /projects/{id}/documents`, validar os dados de entrada, persistir o documento com EF Core, devolver os status HTTP apropriados e criar testes unitários e de integração.

Se o PR cobre o checklist e você explica validação, persistência e os testes, o bloco de back-end atingiu a base para o front-end.

## Entrega

1. Repositório ou pasta própria (não commitar em `blocks/` como se fosse o seu trabalho).
2. PR com como rodar: `dotnet test` e `docker compose up`.
3. Sem secrets reais no Git.
