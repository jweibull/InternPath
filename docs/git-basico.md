# Git básico

Etapa 1 do currículo. Objetivo: fluxo mínimo para trabalhar neste repositório.

## Conceitos

| Comando | Para quê |
| --- | --- |
| `git clone <url>` | Copiar o repositório para a máquina |
| `git status` | Ver o que mudou |
| `git add <arquivo>` | Preparar arquivos para o commit |
| `git commit -m "mensagem"` | Registrar um snapshot local |
| `git branch` / `git switch -c <nome>` | Listar / criar e mudar de branch |
| `git pull` | Trazer commits do remoto |
| `git push -u origin <branch>` | Enviar a branch |
| `git merge <branch>` | Integrar outra branch na atual |
| `.gitignore` | Arquivos que o Git não deve versionar (`bin/`, `obj/`, `.env`) |

## Fluxo deste treinamento

```
main (não commitar trabalho de exercício aqui)
  └── block-01-seu-nome
        └── PR para revisão do mentor
```

1. Clone ou fork.
2. `git switch -c block-01-fundamentos`
3. Implemente o console do bloco 1 (ou os checkpoints se já existir código seu).
4. `git add` + `git commit` com mensagem no imperativo, em inglês, focada no *porquê*: `Add in-memory project listing to the CLI`.
5. `git push -u origin block-01-fundamentos`
6. Abra um Pull Request.

## Conflitos simples

Se `git pull` ou `git merge` parar com conflito:

1. Abra o arquivo e procure `<<<<<<<`, `=======`, `>>>>>>>`.
2. Escolha o código correto (ou junte os dois).
3. Remova os marcadores.
4. `git add` do arquivo e `git commit` (ou continue o merge).

Não use `git push --force` em `main`.

## Checkpoint

- [ ] Repositório clonado
- [ ] Branch de feature criada
- [ ] Pelo menos um commit com mensagem clara
- [ ] Pull Request aberto (mesmo que o código ainda esteja incompleto)
