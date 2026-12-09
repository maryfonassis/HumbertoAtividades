<!--
Relatório de impacto da sincronização
- Mudança de versão: modelo → 1.0.0
- Princípios modificados: marcadores do modelo → princípios da API REST Biblioteca
- Seções adicionadas: restrições técnicas e funcionais; fluxo de desenvolvimento
- Seções removidas: nenhuma
- TODOs pendentes: nenhum
-->

# Constituição da API REST Biblioteca

## Princípios Fundamentais

### I. Simplicidade e escopo controlado

A solução DEVE aplicar YAGNI e manter a implementação simples, direta e suficiente para o
escopo aprovado. A API DEVE atender somente ao CRUD de Livro nesta etapa, sem antecipar
funcionalidades de usuários, empréstimos, autenticação ou interface gráfica.

### II. Arquitetura em quatro projetos

A solução DEVE ser organizada em exatamente quatro projetos: Domain, Application,
Infrastructure e API. Domain DEVE ser independente; Application e Infrastructure DEVEM depender
de Domain; API DEVE compor os serviços da aplicação e expor a composição HTTP. Dependências
entre camadas DEVEM respeitar essa direção para preservar separação de responsabilidades.

### III. Domínio e contratos explícitos

O domínio DEVE conter as regras e abstrações essenciais de Livro sem depender de frameworks de
persistência ou detalhes de infraestrutura. O acesso a dados DEVE usar Repository Pattern, com
a interface do repositório definida em Domain e sua implementação fornecida por Infrastructure.
O contrato DEVE ser pequeno, coeso e orientado ao caso de uso de CRUD de Livro.

### IV. Implementação técnica mínima

A API DEVE usar .NET 10 com Controllers, injeção de dependência e documentação OpenAPI.
Infrastructure DEVE fornecer somente uma lista em memória como persistência nesta etapa. Banco de
dados, Entity Framework e qualquer mecanismo de persistência externa NÃO DEVEM ser introduzidos.
Os serviços DEVEM ser registrados por injeção de dependência, evitando instanciação manual nas
Controllers.

### V. API previsível e validada

Entradas de Livro DEVEM ser validadas antes da execução dos casos de uso. Controllers DEVEM
retornar respostas HTTP coerentes com o resultado da operação, incluindo códigos de sucesso,
validação, recurso inexistente e criação. Os contratos expostos DEVEM ser documentados por
OpenAPI, e alterações incompatíveis DEVEM ser justificadas e refletidas na documentação.

## Restrições Técnicas e Funcionais

O produto desta constituição é uma API REST para Livro. O escopo permitido compreende cadastrar, listar,
consultar, atualizar e excluir livros, com os modelos, contratos, validações e respostas HTTP
necessários para essas operações.

Ficam explicitamente fora do escopo: banco de dados, Entity Framework, autenticação,
autorização, usuários, empréstimos, reservas, notificações, integrações externas e interface
gráfica. A lista em memória não precisa preservar dados após o encerramento da aplicação.

## Fluxo de Desenvolvimento

Cada alteração DEVE preservar a independência de Domain e a direção de dependências definida
nesta constituição. Antes de ser considerada concluída, uma alteração DEVE verificar compilação,
validações, contratos HTTP e documentação OpenAPI afetados. Complexidade adicional, nova
dependência ou expansão de escopo DEVE ser justificada e formalizada por alteração desta
constituição ou da especificação correspondente.

## Governança

Esta constituição prevalece sobre práticas conflitantes do projeto. Alterações DEVEM descrever
o impacto nos princípios, atualizar a versão conforme as regras semânticas e registrar a data da
alteração. Versão MAJOR indica remoção ou redefinição incompatível de princípio; MINOR indica
novo princípio ou expansão material; PATCH indica esclarecimento ou correção não semântica.

Revisões DEVEM verificar a estrutura dos quatro projetos, a direção das dependências, o uso do
Repository Pattern, a persistência em memória, a injeção de dependência, as validações, as
respostas HTTP e o OpenAPI. Qualquer trabalho fora do CRUD de Livro DEVE ser recusado ou
formalmente colocado fora desta etapa.

**Versão**: 1.0.0 | **Ratificada**: 2026-12-09 | **Última alteração**: 2026-12-09
