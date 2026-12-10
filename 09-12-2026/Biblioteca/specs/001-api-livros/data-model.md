# Modelo de dados

| Campo | Tipo | Regra |
| --- | --- | --- |
| Livro.Id | int | Positivo, gerado automaticamente e imutável. |
| Livro.Titulo | string | Obrigatório e com conteúdo após remover espaços nas extremidades. |
| Livro.Autor | string | Obrigatório e com conteúdo após remover espaços nas extremidades. |
| Livro.AnoPublicacao | int | De 1 ao ano atual do servidor, inclusive. |
| Livro.Disponivel | bool | Obrigatório em operações de escrita. Aceita true e false. |

Titulo e Autor formam a chave de negócio, comparada sem distinção de maiúsculas e minúsculas. Uma atualização só conflita se a chave pertencer a outro ID. A lista inicia vazia.
