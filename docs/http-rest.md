# HTTP e REST

Etapa 8. Leia isto **antes** do curso de REST APIs in .NET. O arquivo `InternPath.http` do bloco 3 é o laboratório.

## Request e response

```
Cliente                         Servidor
   |  POST /projects              |
   |  Content-Type: application/json
   |  { "name": "Line A" }        |
   | ---------------------------->|
   |  201 Created                 |
   |  Location: /projects/{id}    |
   |  { "id": "...", "name": ... }|
   | <----------------------------|
```

## Verbos neste treinamento

| Verbo | Recurso | Idempotente? | Uso |
| --- | --- | --- | --- |
| `GET` | `/projects`, `/projects/{id}` | Sim | Ler. Sem efeito colateral. |
| `POST` | `/projects`, `/projects/{id}/documents` | Não | Criar. |
| `PUT` | `/projects/{id}` | Sim | Substituir o recurso. |
| `PATCH` | `/projects/{id}` | Depende | Parcial — checkpoint do bloco 3. |
| `DELETE` | `/projects/{id}`, `/documents/{id}` | Sim | Remover. |

Idempotente: repetir a mesma requisição deixa o servidor no mesmo estado. `DELETE` de um id já inexistente pode ser 404 ou 204; neste curso usamos **404** quando o recurso não existe, para o contrato ficar explícito.

## Status codes que você deve acertar

| Código | Quando |
| --- | --- |
| 200 | GET/PUT com corpo |
| 201 | POST criou; envie `Location` |
| 204 | DELETE com sucesso, sem corpo |
| 400 | Payload inválido (validação) |
| 404 | Projeto ou documento não existe |
| 409 | Conflito de regra (nome duplicado; apagar projeto com documentos) |
| 500 | Erro não tratado — o middleware deve transformar em `ProblemDetails` |

## Headers e JSON

- Request: `Content-Type: application/json`, `Accept: application/json`
- Path: `/projects/{id}` — identifica o recurso
- Query: `/projects/{id}/documents?status=Published` — filtra, não identifica

## Autenticação vs autorização

- **Autenticação**: quem é você (login, token).
- **Autorização**: o que você pode fazer.

Este treinamento **não** inclui JWT no caminho principal. Saiba a diferença; implementação fica extra no projeto final.

## Recurso REST

URL nomeia **substantivos**, não verbos:

- Certo: `POST /projects/{id}/documents`
- Errado: `POST /createDocument`

O arquivo `.http` do bloco 3 cobre GET/POST/PUT/DELETE e os 400/404/409.
