# Bloco 3 — API web

Etapas 8–12: HTTP/REST, REST APIs in .NET, Swagger/OpenAPI, configuration, logging e exceções.

API ASP.NET Core **sem banco** — os repositórios continuam in-memory.

## Cursos e guias

| # | Conteúdo |
| --- | --- |
| 8 | [HTTP e REST](../../docs/http-rest.md) |
| 9 | Dometrain — REST APIs in .NET |
| 10 | Swagger UI em `/swagger` (Development) |
| 11 | `appsettings*.json`, env vars, Options Pattern (`CatalogOptions`) |
| 12 | `ILogger` estruturado + `ApiExceptionHandler` → `ProblemDetails` |

## Endpoints

```
GET/POST          /projects
GET/PUT/DELETE    /projects/{id}
GET/POST          /projects/{id}/documents
DELETE            /documents/{id}
```

Status combinados neste snapshot: 200, 201, 204, 400, 404, 409.

## Como rodar

```bash
cd blocks/03-web-api
dotnet run --project src/InternPath.Api --launch-profile http
```

- Swagger: http://localhost:5089/swagger
- Contrato OpenAPI: http://localhost:5089/openapi/v1.json
- Laboratório HTTP: `src/InternPath.Api/InternPath.http` (REST Client no VS Code / Cursor)

A memória zera a cada restart. Seed: `Line A` / `Line B`.

## Configuration

`Catalog` em `appsettings.json`, sobrescrito em Development. Segredo dummy:

```bash
# PowerShell
$env:Catalog__DemoSecret = "from-environment"
dotnet run --project src/InternPath.Api --launch-profile http
```

No log de startup aparece `DemoSecretConfigured=True`, nunca o valor.

## Checkpoints (PR)

1. Leia [http-rest.md](../../docs/http-rest.md) e rode os requests 400/404/409 no `.http`.
2. Adicione `GET /projects/{id}/documents?status=Draft|Published` **ou** `PATCH /projects/{id}`.
3. Suba o nível de log de `InternPath` e mostre no PR um trecho de log estruturado (`ProjectId`).
4. Defina `Catalog__DemoSecret` por variável de ambiente.

## Critério de conclusão

Você implementa um endpoint novo com validação, status HTTP corretos e contrato visível no Swagger, ainda sem banco.
