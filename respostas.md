# Respostas teóricas de SDD

## 1. Conceitos de SDD

Spec-Driven Development (SDD) é uma forma de organizar o desenvolvimento em torno de uma especificação revisável. Antes de escrever código, a equipe descreve o problema, delimita o escopo e define comportamentos esperados e critérios de aceitação. Essas decisões orientam o plano técnico, a divisão em tarefas e a verificação da entrega. A especificação fica versionada e pode evoluir quando os requisitos mudam. [1]

Ao usar apenas prompts avulsos, o contexto costuma ficar espalhado pelo histórico da conversa. A IA precisa inferir as decisões que ficaram implícitas e pode adotar interpretações diferentes a cada pedido. No SDD, os prompts continuam fazendo parte do trabalho, e os requisitos e as decisões revisadas ficam registrados em arquivos consultados em cada etapa. [1]

- Menos retrabalho. A equipe pode resolver dúvidas antes de implementar. Por exemplo, combinar antecipadamente que duplicidades retornam HTTP 409 orienta tanto o código quanto a verificação.

- Rastreabilidade. Cada tarefa pode apontar para um requisito, e cada requisito pode ser verificado com um critério de aceitação. Assim fica mais fácil identificar o que foi entregue e avaliar o impacto de uma mudança.

## 2. GitHub Spec Kit

- Constitution. Registra princípios que orientam o projeto, como simplicidade, separação de responsabilidades e padronização de respostas HTTP.

- Specify. Descreve o que o produto precisa fazer e por quê, com requisitos, histórias de usuário e critérios de aceitação.

- Plan. Define como atender à especificação, registrando tecnologias, arquitetura, dependências e decisões técnicas.

- Tasks. Divide o plano em atividades executáveis, com sequência, dependências e vínculo com as histórias de usuário.

- Implement. Executa as tarefas com base nos documentos e permite conferir o código produzido com os requisitos e critérios definidos. [1]

Definir esses elementos antes da geração do código dá à equipe a oportunidade de corrigir interpretações e avaliar escolhas técnicas enquanto ainda são fáceis de mudar. Também delimita o trabalho da IA. Na biblioteca, o agente já sabe quais operações são esperadas, onde cada regra deve ficar e como comprovar o resultado.

## 3. Arquitetura de software

- Domínio (Biblioteca.Domain). Contém a entidade Livro, suas regras de negócio e o contrato ILivroRepository. Pode, por exemplo, exigir título e autor válidos e proteger a identidade do livro. É independente das demais camadas.

- Aplicação (Biblioteca.Application). Organiza os casos de uso, como cadastrar ou atualizar um livro. Coordena o domínio e o repositório por meio do contrato e usa DTOs para representar dados de entrada e saída.

- Infraestrutura (Biblioteca.Infrastructure). Implementa o acesso aos dados. Neste projeto, LivroRepository implementa ILivroRepository e mantém os livros em uma lista em memória.

- Apresentação (Biblioteca.API). Usa Controllers para receber requisições, chamar os casos de uso e traduzir o resultado em respostas HTTP. Também configura a injeção de dependência, as rotas e o OpenAPI. [2, 3]

O Repository Pattern oferece aos casos de uso operações sobre os livros por meio de um contrato. Nesta arquitetura, a interface fica no domínio, a infraestrutura implementa o contrato e a API registra a implementação na composição da aplicação. A lógica dos casos de uso pode permanecer igual caso a forma de armazenamento mude. [2, 3]

Para orientar a IA, a constituição pode estabelecer a separação de camadas, o plano pode listar as referências permitidas entre projetos e as tarefas podem indicar em qual projeto cada classe deve ser criada. Na revisão, confere-se se a aplicação depende apenas do domínio, se a lista está restrita à implementação do repositório e se os Controllers apenas coordenam a entrada e a resposta HTTP. Assim, a arquitetura vira um conjunto de critérios verificáveis. [1, 2]

## Referências

- [1] GitHub. [Agentic SDD — documentação do Spec Kit](https://github.github.com/spec-kit/reference/agentic-sdd.html).
- [2] Microsoft Learn. [Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures).
- [3] Microsoft Learn. [Design the infrastructure persistence layer](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design).

## Relato da atividade prática

**Dificuldades encontradas.** O Copilot gerou o checklist de requisitos, mas encontrou um erro ao editar o arquivo de especificação no Visual Studio. Foi preciso completar o arquivo no caminho indicado pelo Spec Kit. A ferramenta também criou a solução vazia inicialmente, embora os quatro projetos já existissem. As referências foram inseridas e a solução passou a abrir com os quatro projetos no Visual Studio.

**Correções no código gerado.** A validação e a comparação da chave de negócio passaram para o domínio. O repositório passou a receber dados válidos e a criar a entidade somente depois de atribuir um ID positivo no mesmo bloqueio da gravação. A API ficou responsável pelo registro de dependências e passou a expor o documento OpenAPI também quando iniciada pelo comando do README. Os DTOs declararam como obrigatórios os quatro campos de escrita.

**Verificação.** Os quatro projetos compilaram no Visual Studio. Foram verificadas 49 requisições HTTP, cobrindo as cinco operações, respostas de erro, colisões concorrentes, IDs únicos e o documento OpenAPI. Uma consulta depois de reiniciar confirmou 200 com lista vazia.

**Uso futuro.** Eu usaria SDD em projetos com regras de negócio, contratos de API ou responsabilidades entre camadas que precisem ser verificadas por outras pessoas. Para mudanças pequenas, manteria uma especificação curta com os critérios de aceitação necessários.
