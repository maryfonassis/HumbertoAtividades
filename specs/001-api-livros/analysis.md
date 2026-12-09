# Análise de consistência antes da implementação

| Requisitos | Histórias | Tarefas | Evidência prevista |
| --- | --- | --- | --- |
| RF-01 | US1–US4 | T004–T010 | Cinco operações e códigos do contrato HTTP |
| RF-02 | US1 e US3 | T002, T004, T006, T008 | ID gerado, único e preservado |
| RF-03 | US1 e US3 | T002, T003, T008 | Validação do corpo e limites de ano |
| RF-04 | US1 e US3 | T002, T004, T006 | Conflito sem distinção de caixa e verificação concorrente |
| RF-05 | US2 e US4 | T005, T007, T009 | Dados entre requisições e lista vazia após reinício |

A revisão com GitHub Copilot identificou pontos a tornar explícitos antes do código. O plano e as tarefas foram atualizados para registrar o bloqueio em criação e atualização, a atribuição de ID dentro da operação protegida, a normalização dos campos, a validação antes de 404 e o retorno de snapshots imutáveis. O roteiro passou a incluir IDs malformados, precedência de validação e IDs distintos sob concorrência.

A referência a research.md foi verificada. O README é uma entrega expressa do enunciado e sua responsabilidade está indicada no plano. A estrutura dos quatro projetos e a ausência de persistência externa estão de acordo com a constituição.
