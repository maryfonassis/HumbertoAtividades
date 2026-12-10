# Tarefas da API de livros

## Fundação

- [x] T001 Criar `Biblioteca.slnx` e os quatro projetos .NET 10 com as referências em [plan.md](plan.md).
- [x] T002 Criar `Biblioteca.Domain/Livro.cs`, regras e `Biblioteca.Domain/ILivroRepository.cs`, cobrindo `Livro.Id`, `Livro.Titulo`, `Livro.Autor`, `Livro.AnoPublicacao` e `Livro.Disponivel` conforme [data-model.md](data-model.md).
- [x] T003 Criar DTOs de entrada e saída em `Biblioteca.Application`. Exigir os quatro campos editáveis no corpo, ignorar ID extra e validar antes de buscar o registro. Aplicar trim, preservar caixa e validar o intervalo do ano.

## Casos de uso

- [x] T004 [US1] Implementar cadastro, unicidade e geração de IDs positivos e distintos sob o mesmo bloqueio da gravação em `Biblioteca.Infrastructure/LivroRepository.cs` e o caso de uso em `Biblioteca.Application/LivroService.cs`.
- [x] T005 [US2] Implementar listagem e consulta nos mesmos projetos, com busca protegida e snapshot de itens imutáveis.
- [x] T006 [US3] Implementar atualização com verificação de duplicidade e substituição sob o mesmo bloqueio, sem conflito com a própria chave e preservando o ID, no repositório e no serviço.
- [x] T007 [US4] Implementar exclusão e tratamento de ID inexistente no repositório e no serviço.

## Apresentação e execução

- [x] T008 Implementar as cinco rotas e os códigos, inclusive 400 para ID malformado e validação anterior ao 404 no PUT, do [contrato HTTP](contracts/http.md) em `Biblioteca.API/Controllers/LivrosController.cs`.
- [x] T009 Configurar Controllers, OpenAPI e injeção de dependência com repositório singleton em `Biblioteca.API/Program.cs`.
- [x] T010 Compilar e executar `Biblioteca.API`, verificar os critérios em [quickstart.md](quickstart.md) e registrar os resultados da execução.

T001 precede T002 e T003. T002 e T003 precedem T004–T007, que fornecem as operações de T008. T009 configura as dependências e T010 valida o conjunto.

## Resultado da verificação

Compilação confirmada no Visual Studio com quatro projetos concluídos e zero falhas. O roteiro foi verificado com 49 requisições HTTP e uma nova consulta após o reinício, que confirmou o acervo vazio.
