# Biblioteca

API REST de livros em C# e ASP.NET Core com .NET 10. O acervo fica em memória e volta vazio ao reiniciar a API.

## Executar pelo terminal

Com o SDK .NET 10, abra um terminal na pasta Biblioteca e execute

```powershell
dotnet build
dotnet run --project Biblioteca.API --urls http://localhost:5080
```

A listagem está em `http://localhost:5080/api/livros`. O documento OpenAPI está em `http://localhost:5080/openapi/v1.json`.

## Executar pelo Visual Studio

Abra `Biblioteca.slnx`, compile a solução com `Ctrl+Shift+B` e inicie o projeto `Biblioteca.API`. Use o endereço informado na saída da aplicação para acessar `/api/livros` e `/openapi/v1.json`.
