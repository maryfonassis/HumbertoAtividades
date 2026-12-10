# Biblioteca

API REST de livros em C# e ASP.NET Core .NET 10. Os dados ficam em memória durante a execução.

## Executar no Visual Studio

1. Abra `Biblioteca.slnx` no Visual Studio 2026, com o SDK .NET 10 e a carga de trabalho de ASP.NET e desenvolvimento Web.
2. Use **Compilação > Compilar Solução** ou pressione `Ctrl+Shift+B`.
3. Execute `Biblioteca.API` com o perfil HTTP local. A API responde em `http://localhost:5080`.

## Executar pelo terminal

Na raiz do repositório, execute

```powershell
dotnet build
dotnet run --project Biblioteca.API --no-launch-profile --urls http://localhost:5080
```

O documento OpenAPI está em `http://localhost:5080/openapi/v1.json`.

| Operação | Caminho | Sucesso |
| --- | --- | --- |
| GET | /api/livros | 200, inclusive com [] |
| GET | /api/livros/{id} | 200 |
| POST | /api/livros | 201 com Location |
| PUT | /api/livros/{id} | 204 |
| DELETE | /api/livros/{id} | 204 |

Exemplo de corpo para POST e PUT

```json
{"titulo":"Quarto de Despejo","autor":"Carolina Maria de Jesus","anoPublicacao":1960,"disponivel":true}
```

## Artefatos do Spec Kit

- [Constituição](.specify/memory/constitution.md)
- [Especificação e esclarecimentos](specs/001-api-livros/spec.md)
- [Plano](specs/001-api-livros/plan.md)
- [Tarefas](specs/001-api-livros/tasks.md)
- [Análise](specs/001-api-livros/analysis.md)
- [Roteiro de verificação](specs/001-api-livros/quickstart.md)
- [Respostas teóricas e reflexão](respostas.md)
