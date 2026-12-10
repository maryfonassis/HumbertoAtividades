# Roteiro de verificação

1. Abra `Biblioteca.slnx` no Visual Studio, compile os quatro projetos e execute `Biblioteca.API`. Pelo terminal, use `dotnet run --project Biblioteca.API --urls http://localhost:5080` na raiz da solução.
2. Consulte o acervo recém-iniciado e confira 200 e [].
3. Cadastre um livro e confira 201, ID gerado e Location que resolve em GET 200. Confira a listagem.
4. Cadastre o mesmo título e autor em caixa diferente e confira 409. Cadastre o mesmo título de outro autor e confira 201.
5. Envie título ou autor em branco, ano zero, ano futuro, disponibilidade ausente e JSON malformado. Confira 400. Verifique que ano 1, ano corrente e disponibilidade false são aceitos.
6. Atualize o primeiro livro mantendo sua chave e confirme 204 sem corpo e ID preservado. Tente atualizar para a chave de outro livro e confirme 409 com dados anteriores preservados.
7. Envie ID adicional no corpo de POST e PUT e confira que o ID do corpo não altera o registro.
8. Consulte, atualize e exclua um ID ausente e confira 404. Exclua um livro existente e confira 204, seguido de 404 em consulta e exclusão.
9. Envie múltiplos cadastros simultâneos com a mesma chave e confira que só um retorna 201.
10. Consulte /openapi/v1.json e confira operações e respostas. Reinicie o processo e confira 200 e [].
11. Envie IDs não inteiros na rota e confirme 400. Envie corpo inválido para ID ausente em PUT e confirme 400 antes da busca.
12. Cadastre simultaneamente livros com chaves distintas e confirme IDs positivos e distintos.
