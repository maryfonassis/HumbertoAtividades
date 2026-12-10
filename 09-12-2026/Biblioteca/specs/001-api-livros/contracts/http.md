# Contrato HTTP de livros

| Método e caminho | Sucesso | Erros previstos |
| --- | --- | --- |
| GET /api/livros | 200 com array JSON, inclusive [] | — |
| GET /api/livros/{id} | 200 e o livro | 400, 404 |
| POST /api/livros | 201, livro criado e Location para /api/livros/{id} | 400, 409 |
| PUT /api/livros/{id} | 204 sem corpo | 400, 404, 409 |
| DELETE /api/livros/{id} | 204 sem corpo | 400, 404 |

POST e PUT recebem os quatro campos editáveis. Exemplo

```json
{"titulo":"Quarto de Despejo","autor":"Carolina Maria de Jesus","anoPublicacao":1960,"disponivel":true}
```

A representação de saída inclui também `id`. Um campo `id` adicional no corpo é ignorado. O documento OpenAPI é servido em `/openapi/v1.json`.
