# Mocks, stubs e test doubles

Etapa 17. Complemento curto do curso de unit testing. O exemplo concreto está nos testes do [bloco 5](../blocks/05-testing-docker).

## Vocabulário

| Double | O que faz | Neste treinamento |
| --- | --- | --- |
| Fake | Implementação real, simplificada (lista em memória) | Preferido para repositórios |
| Stub | Devolve um valor combinado | Dados de entrada de um colaborador |
| Mock | Verifica se foi chamado (interação) | Só quando o *comportamento* da chamada importa |

## Quando mockar

- Colaborador externo: e-mail, HTTP de terceiro, relógio se o tempo for a regra.
- Interface cara de subir no teste de unidade.

## Quando não mockar

- O próprio `ProjectService` que você quer testar.
- Repositório, se um fake in-memory cobre o contrato — mockar `IProjectRepository` só para devolver uma lista ensina pouco sobre a regra de nome único.
- EF `DbContext` em teste de unidade da regra de negócio: teste o serviço com fake; deixe o `DbContext` para teste de integração.

## Regra prática

Se o teste quebra quando você renomeia um método interno, mas a regra de negócio continua correta, você mockou demais.

Checkpoint do bloco 5: dois testes de unidade com **fake** de repositório e no máximo um teste que usa mock (por exemplo, garantir que `DeleteAsync` **não** é chamado quando ainda existem documentos).
