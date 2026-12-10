# Respostas teóricas de SDD

## 1. Conceitos de SDD

Eu entendi o SDD como uma forma de combinar o que o sistema precisa fazer antes de começar a programar. Primeiro escrevo os requisitos e como vou conferir se foram atendidos. Depois penso na solução técnica e separo o trabalho em tarefas. Se uma regra mudar, posso atualizar a especificação e ver o que precisa mudar no código. [1]

Quando uso só prompts, os detalhes ficam espalhados pela conversa. Se eu pedir o cadastro de livros hoje e a atualização depois, posso acabar deixando de repetir uma regra importante. Na especificação da biblioteca, por exemplo, ficou registrado que o mesmo título e autor não podem aparecer duas vezes, tanto no cadastro quanto na atualização. [1]

- **Menos retrabalho.** Dá para resolver dúvidas antes de escrever o código. Saber que um livro duplicado deve retornar HTTP 409 já orienta a implementação e o teste.
- **Mais facilidade para conferir a entrega.** Posso voltar aos requisitos e verificar cada um. Um exemplo é testar se a listagem retorna HTTP 200 com uma lista vazia quando ainda não há livros.

## 2. GitHub Spec Kit

- **Constitution.** Define as regras gerais do projeto. Na biblioteca, uma delas foi separar as responsabilidades em quatro projetos.
- **Specify.** Descreve o que o sistema deve fazer. Aqui entrou o que acontece ao cadastrar, listar, buscar, atualizar e excluir um livro.
- **Plan.** Define como a solução será feita. Nessa etapa entram escolhas como usar .NET 10, Controllers e um repositório com uma lista em memória.
- **Tasks.** Divide o plano em tarefas menores. Por exemplo, criar a entidade e o contrato do repositório antes de implementar os endpoints.
- **Implement.** É a etapa de escrever o código seguindo as tarefas e conferir se ele atende à especificação. [1]

Fazer essas etapas antes de programar me ajuda a tomar decisões com calma. Por exemplo, eu já sabia que a lista deveria manter os dados entre requisições e que cada operação tinha um código HTTP esperado. Com isso escrito, fica mais fácil orientar a geração do código e revisar o resultado depois.

## 3. Arquitetura de software

- **Domínio.** É onde ficam a entidade Livro e as regras do livro. Por exemplo, título e autor precisam ter conteúdo e o ano deve estar dentro do intervalo permitido. O contrato `ILivroRepository` também fica aqui.
- **Aplicação.** Organiza os casos de uso. O serviço recebe os dados de entrada, chama o domínio e o repositório e devolve o resultado. Os DTOs representam os dados que entram e saem.
- **Infraestrutura.** Implementa o repositório. Na biblioteca, é aqui que está a lista em memória e onde os livros são gravados, consultados e excluídos.
- **Apresentação (API).** Recebe as requisições nos Controllers, chama o serviço e devolve o código HTTP correspondente. Também é onde ficam a configuração das dependências e o OpenAPI. [2, 3]

Para mim, o Repository Pattern ficou mais fácil de entender quando separei a interface da implementação. O serviço usa o `ILivroRepository` para pedir uma operação. A implementação é que sabe como guardar e buscar os livros na lista. Se a forma de armazenar mudar, dá para trocar a implementação mantendo o contrato usado pelo serviço. [2, 3]

O SDD ajuda a IA a seguir essa divisão porque o plano descreve onde cada classe deve ficar e quais projetos podem depender uns dos outros. Na revisão, eu consigo conferir se o Controller chamou o serviço, se a validação ficou no domínio e se a lista ficou só no repositório. [1, 2]

## Referências

- [1] GitHub. [Agentic SDD — documentação do Spec Kit](https://github.github.com/spec-kit/reference/agentic-sdd.html).
- [2] Microsoft Learn. [Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures).
- [3] Microsoft Learn. [Design the infrastructure persistence layer](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design).

## Relato da atividade prática

**Dificuldades que encontrei.** Uma das partes que mais deu trabalho foi decidir onde colocar cada regra. A validação de título, autor e ano começou no serviço de aplicação, mas fazia parte das regras do livro. Também precisei entender como manter os livros disponíveis de uma requisição para outra e como impedir que dois cadastros ao mesmo tempo passassem na verificação de duplicidade.

**O que corrigi.** Passei a validação para o domínio e deixei o serviço coordenar o cadastro e a atualização. Registrei uma única instância do repositório para compartilhar a lista. Coloquei a verificação de duplicidade, a geração do ID no cadastro e a gravação dentro do mesmo bloqueio. Na atualização, a comparação ignora o próprio livro, então é possível alterar a disponibilidade mantendo o mesmo título e autor. Se a combinação pertencer a outro livro, a API retorna HTTP 409.

**Como conferi.** Compilei os quatro projetos no Visual Studio e testei as cinco operações. Também conferi casos de ano inválido, livro inexistente e cadastro simultâneo com o mesmo título e autor. Depois de reiniciar a API, fiz outra consulta para confirmar que o acervo voltava vazio.

**Se eu usaria SDD de novo.** Sim. Eu usaria principalmente em projetos com várias regras ou que precisem ser divididos em camadas. Nesta atividade, o roteiro me ajudou a saber o que testar além do cadastro funcionar. Em um projeto menor, eu faria uma especificação mais curta, com os requisitos e os testes principais.
