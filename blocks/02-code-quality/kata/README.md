# Kata — refatore este código

`GodCatalog.cs` funciona (dá para criar projeto e documento), mas está propositalmente ruim.

Não adicione este arquivo ao `.csproj`. O snapshot em `src/` já é a direção da refatoração.

## O que fazer

1. Leia `GodCatalog.cs`.
2. Anote **pelo menos 3 violações** (SRP, DIP, OCP, nomes, I/O misturado com regra, estado estático, SQL concatenado, `DateTime.Now` na regra, etc.).
3. Refatore no *seu* código (partindo do bloco 1 ou deste snapshot) até ter serviços + repositórios + DI.
4. Abra um PR com a lista de violações no corpo e o diff da refatoração.

## Checklist de review (use no PR do colega também)

- [ ] Uma classe, uma responsabilidade
- [ ] Regras de negócio sem `Console` / `File` / SQL
- [ ] Dependências atrás de interfaces
- [ ] Lifetimes explícitos no `Program.cs`
- [ ] Nomes que um recém-chegado entende
