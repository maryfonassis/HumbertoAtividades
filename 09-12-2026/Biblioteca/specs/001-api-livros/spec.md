# Especificação da API de livros

**Funcionalidade** 001-api-livros | **Data** 2026-12-09

## Histórias de usuário

### US1 — Cadastrar um livro (P1)

Como responsável pelo acervo, quero cadastrar livros para manter o catálogo atualizado.

1. Com título, autor, ano e disponibilidade válidos, POST /api/livros retorna 201, livro com ID atribuído e Location para consultar esse registro.
2. Com título ou autor ausente, vazio ou apenas espaços, ou ano fora do intervalo de 1 ao ano atual, o cadastro retorna 400 sem incluir livro.
3. Com a mesma combinação de título e autor de um livro existente, mesmo com caixa diferente, o cadastro retorna 409. Títulos iguais de autores diferentes podem coexistir.

### US2 — Listar e consultar os livros (P1)

Como responsável pelo acervo, quero localizar um livro específico e visualizar todos os cadastrados.

1. GET /api/livros retorna 200 e um array de livros. Se o acervo está vazio, retorna 200 e [].
2. GET /api/livros/{id} retorna 200 e o livro com o identificador consultado, ou 404 quando ele não existe.

### US3 — Atualizar um livro (P2)

Como responsável pelo acervo, quero corrigir os dados ou registrar a disponibilidade de um livro existente.

1. PUT /api/livros/{id} com dados válidos atualiza os campos editáveis, preserva o ID e retorna 204 sem corpo. Alterar o próprio livro mantendo a chave é permitido.
2. Dados inválidos retornam 400. Com dados válidos, um ID inexistente retorna 404.
3. Se a combinação pedida pertence a outro livro, inclusive com diferença de caixa, retorna 409 e a representação anterior permanece igual.

### US4 — Excluir um livro (P2)

Como responsável pelo acervo, quero excluir um registro que saiu da biblioteca.

1. DELETE /api/livros/{id} retorna 204 sem corpo quando remove o livro. A listagem passa a omiti-lo e a consulta posterior retorna 404.
2. A exclusão de um ID inexistente retorna 404.

## Requisitos funcionais

- **RF-01** Disponibilizar as cinco operações de US1–US4 nos caminhos e com os resultados previstos.
- **RF-02** Gerar o ID automaticamente, com unicidade e imutabilidade.
- **RF-03** Validar título, autor e ano na criação e na atualização.
- **RF-04** Impedir duplicidades na criação e atualização por título e autor sem distinção de caixa.
- **RF-05** Manter os livros consultáveis entre requisições do mesmo processo. Reiniciar pode limpar o acervo.

## Entidade

Livro tem Id (int), Titulo (string), Autor (string), AnoPublicacao (int) e Disponivel (bool).

## Critérios de sucesso

- Todas as operações retornam os códigos HTTP e corpos especificados.
- Os cenários incluem acervo vazio, limites do ano, termos em branco, ID ausente e duplicidade em cadastro e atualização.
- Um livro cadastrado permanece consultável nas requisições seguintes até sua atualização, exclusão ou o reinício da aplicação.

O trabalho abrange apenas o acervo de livros. Empréstimos, usuários, autenticação e interface gráfica ficam fora do escopo.

## Esclarecimentos — 2026-12-09

- POST e PUT recebem Titulo, Autor, AnoPublicacao e Disponivel. PUT substitui os quatro campos. Disponivel é obrigatório e aceita true e false.
- O Id é gerado na criação e vem da URL na atualização. Um id enviado no JSON é ignorado. O Location do cadastro aponta para /api/livros/{id}.
- Titulo e Autor não aceitam nulo, vazio ou apenas espaços. Removem-se espaços nas extremidades antes de armazenar e comparar. Preserva-se a caixa na resposta e ignora-se apenas na comparação de unicidade entre registros diferentes.
- Valida-se o ano na data da escrita, pelo ano local do servidor. Zero, valores negativos e futuros são inválidos. Valida-se o corpo antes da busca do livro, retornando 400 para corpo inválido e 404 para ID ausente com corpo válido.
- A atividade usa Controller e acervo em memória. Banco de dados e Entity Framework ficam fora do escopo.
- Um identificador não inteiro na rota retorna 400.
