# Git — fluxo de equipe e Code Review

Etapa 21. Só faz sentido depois de já ter código de API, testes e PRs reais.

## Feature branches

Uma branch por tarefa, a partir de `main` atualizado:

```bash
git switch main
git pull
git switch -c feat/add-document-status-filter
```

Prefixos úteis: `feat/`, `fix/`, `test/`, `docs/`.

## Pull Request

O PR é o artefato de entrega, não um anexo do código.

Inclua no corpo:

- O que mudou e por quê
- Como testar (comando, arquivo `.http`, ou `docker compose up`)
- Status HTTP / casos de borda cobertos
- Screenshots do Swagger só se o contrato mudou

## Code review

Quem revisa olha, nesta ordem:

1. A mudança resolve o pedido?
2. Regras de negócio e status HTTP
3. Nomes, responsabilidades, DI
4. Testes que falhariam se a regra quebrasse
5. Segredos, connection strings, logs demais

Quem abre o PR responde comentários com commit novo ou discussão — não com “ok” vazio.

## Mensagens de commit

Imperativo, em inglês, uma linha de contexto:

```
Reject deleting a project that still has documents
```

Evite `fix`, `update`, `changes` sozinhos.

## Squash e rebase (o essencial)

- **Squash** no merge do PR: a `main` recebe um commit limpo por tarefa.
- **Rebase** da sua branch em `main` atualiza o histórico *antes* do merge. Se não tiver conforto, peça `merge` simples ao mentor.
- Conflitos no rebase: resolva arquivo a arquivo, `git add`, `git rebase --continue`. `git rebase --abort` desfaz.

Não dê rebase em branch que outras pessoas já estão usando.

## Checkpoint

Abra o PR do bloco 5 (ou do projeto final) com:

- [ ] Branch com nome de tarefa
- [ ] Descrição de como reproduzir
- [ ] Evidência: testes passando e/ou `docker compose up`
- [ ] Sem connection string com senha commitada
