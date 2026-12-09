# Plano de implementação — API de livros

**Data** 2026-12-09 | **Especificação** [spec.md](spec.md)

## Contexto técnico

C# e .NET 10, ASP.NET Core Web API com Controllers e pacote Microsoft.AspNetCore.OpenApi. Solução `Biblioteca.slnx`, abrível no Visual Studio 2026. O processo mantém o acervo em `List<Livro>` por meio de um repositório singleton.

| Projeto | Responsabilidade | Referências diretas |
| --- | --- | --- |
| Biblioteca.Domain | Entidade, validação de invariantes, chave de unicidade e ILivroRepository | Nenhuma |
| Biblioteca.Application | DTOs, serviço e coordenação dos casos de uso | Domain |
| Biblioteca.Infrastructure | Implementação LivroRepository com lista e IDs em memória | Domain |
| Biblioteca.API | Controllers, OpenAPI e composição do contêiner | Application, Infrastructure |

## Verificação da constituição

- O domínio permanece independente e apenas o ponto de composição da API registra a implementação concreta.
- Os casos de uso e os DTOs ficam na aplicação. O Controller faz binding e traduz resultados para HTTP.
- O repositório mantém a coleção entre requisições, usa o mesmo bloqueio para verificar a chave, gerar o próximo ID positivo na criação e gravar em POST e PUT. Busca e snapshots da lista são protegidos pelo bloqueio e devolvem dados imutáveis.
- São entregues apenas as cinco operações de Livro e a documentação OpenAPI.

## Fases

1. Fechar em [research.md](research.md) as decisões de concorrência, tempo de vida e geração do documento OpenAPI.
2. Documentar os campos em [data-model.md](data-model.md) e os códigos esperados em [contracts/http.md](contracts/http.md).
3. Usar [quickstart.md](quickstart.md) para verificar as histórias após a implementação. O README.md deve registrar os passos de compilação e execução exigidos na entrega.

A revisão pós-projeto confirma os quatro pontos da verificação da constituição.
