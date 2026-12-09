# Checklist de Qualidade dos Requisitos: API REST de Livros

**Propósito**: Validar a completude, clareza e consistência dos requisitos da feature.
**Feature**: [spec.md](../spec.md)

## Completude dos Requisitos

- [ ] O escopo cobre explicitamente cadastro, listagem, consulta, atualização e exclusão.
- [ ] Os cinco campos de Livro têm tipo e regras documentados.
- [ ] Os códigos HTTP de sucesso e erro estão definidos para todas as operações.
- [ ] O cabeçalho `Location` e seu formato estão especificados para o cadastro.
- [ ] A geração automática e a imutabilidade do `Id` estão descritas.
- [ ] As regras de validação de título, autor e ano estão completas.
- [ ] A unicidade composta de título e autor está definida para cadastro e atualização.
- [ ] As exclusões de escopo estão explícitas.

## Clareza e Não Ambiguidade

- [ ] O significado de “sem distinguir caixa” está claro para título e autor.
- [ ] Está claro que a comparação de duplicidade considera o par título-autor.
- [ ] Está claro que a atualização não conflita com o próprio livro.
- [ ] Está claro que o `Id` é controlado pelo servidor e não pode ser alterado.
- [ ] Está claro que “ano atual” é avaliado no momento da validação.
- [ ] Está claro o comportamento para lista sem registros (`200 OK` e `[]`).

## Consistência dos Requisitos

- [ ] As histórias de usuário e os requisitos funcionais usam os mesmos caminhos HTTP.
- [ ] Os cenários de aceitação são compatíveis com os códigos HTTP definidos.
- [ ] As regras de erro não contradizem as regras de sucesso.
- [ ] Os critérios de sucesso refletem os fluxos prioritários da feature.
- [ ] O escopo não introduz empréstimos, usuários ou autenticação.

## Qualidade dos Critérios de Aceitação

- [ ] Cada história possui prioridade, valor esperado e teste independente.
- [ ] Cada operação CRUD possui pelo menos um cenário de sucesso.
- [ ] Cada operação aplicável possui cenário para recurso inexistente.
- [ ] Os cenários de payload inválido e conflito de unicidade são verificáveis.
- [ ] O comportamento de preservação do `Id` está coberto na atualização.

## Cobertura de Cenários e Casos de Borda

- [ ] Título nulo, vazio e composto somente por espaços estão cobertos.
- [ ] Autor nulo, vazio e composto somente por espaços estão cobertos.
- [ ] Anos zero, negativos e posteriores ao ano atual estão cobertos.
- [ ] Comparações com diferenças de maiúsculas e minúsculas estão cobertas.
- [ ] Atualização mantendo os próprios dados de unicidade está coberta.
- [ ] Livro inexistente em GET, PUT e DELETE está coberto.
- [ ] Catálogo vazio está coberto como resposta de sucesso.

## Restrições e Premissas

- [ ] A especificação declara que a feature se limita ao CRUD de Livro.
- [ ] A especificação declara que não há banco de dados ou Entity Framework.
- [ ] A especificação declara que não há interface gráfica.
- [ ] As premissas sobre o identificador, o ano atual e a comparação de unicidade estão registradas.

## Observações

- Itens devem permanecer desmarcados até a revisão dos requisitos.
- Este checklist valida a qualidade da especificação; não representa testes de implementação.
