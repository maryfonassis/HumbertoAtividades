# Checklist de Qualidade dos Requisitos: API REST de Livros

**Propósito**: Validar a completude, clareza e consistência dos requisitos da feature.
**Feature**: [spec.md](../spec.md)

## Completude dos Requisitos

- [x] O escopo cobre explicitamente cadastro, listagem, consulta, atualização e exclusão.
- [x] Os cinco campos de Livro têm tipo e regras documentados.
- [x] Os códigos HTTP de sucesso e erro estão definidos para todas as operações.
- [x] O cabeçalho `Location` e seu formato estão especificados para o cadastro.
- [x] A geração automática e a imutabilidade do `Id` estão descritas.
- [x] As regras de validação de título, autor e ano estão completas.
- [x] A unicidade composta de título e autor está definida para cadastro e atualização.
- [x] As exclusões de escopo estão explícitas.

## Clareza e Não Ambiguidade

- [x] O significado de “sem distinguir caixa” está claro para título e autor.
- [x] Está claro que a comparação de duplicidade considera o par título-autor.
- [x] Está claro que a atualização não conflita com o próprio livro.
- [x] Está claro que o `Id` é controlado pelo servidor e não pode ser alterado.
- [x] Está claro que “ano atual” é avaliado no momento da validação.
- [x] Está claro o comportamento para lista sem registros (`200 OK` e `[]`).

## Consistência dos Requisitos

- [x] As histórias de usuário e os requisitos funcionais usam os mesmos caminhos HTTP.
- [x] Os cenários de aceitação são compatíveis com os códigos HTTP definidos.
- [x] As regras de erro não contradizem as regras de sucesso.
- [x] Os critérios de sucesso refletem os fluxos prioritários da feature.
- [x] O escopo não introduz empréstimos, usuários ou autenticação.

## Qualidade dos Critérios de Aceitação

- [x] Cada história possui prioridade, valor esperado e teste independente.
- [x] Cada operação CRUD possui pelo menos um cenário de sucesso.
- [x] Cada operação aplicável possui cenário para recurso inexistente.
- [x] Os cenários de payload inválido e conflito de unicidade são verificáveis.
- [x] O comportamento de preservação do `Id` está coberto na atualização.

## Cobertura de Cenários e Casos de Borda

- [x] Título nulo, vazio e composto somente por espaços estão cobertos.
- [x] Autor nulo, vazio e composto somente por espaços estão cobertos.
- [x] Anos zero, negativos e posteriores ao ano atual estão cobertos.
- [x] Comparações com diferenças de maiúsculas e minúsculas estão cobertas.
- [x] Atualização mantendo os próprios dados de unicidade está coberta.
- [x] Livro inexistente em GET, PUT e DELETE está coberto.
- [x] Catálogo vazio está coberto como resposta de sucesso.

## Restrições e Premissas

- [x] A especificação declara que a feature se limita ao CRUD de Livro.
- [x] A especificação declara que não há banco de dados ou Entity Framework.
- [x] A especificação declara que não há interface gráfica.
- [x] As premissas sobre o identificador, o ano atual e a comparação de unicidade estão registradas.

## Observações

- Checklist revisado após os esclarecimentos de 2026-12-09.
- Este checklist valida a qualidade da especificação; não representa testes de implementação.
