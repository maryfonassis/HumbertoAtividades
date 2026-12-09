using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Execute("""
            CREATE TABLE IF NOT EXISTS Jogo (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL COLLATE NOCASE UNIQUE,
                Genero TEXT NOT NULL COLLATE NOCASE,
                AnoLancamento INTEGER NOT NULL,
                Desenvolvedora TEXT NOT NULL,
                Preco NUMERIC NOT NULL,
                Ativo INTEGER NOT NULL
            );
            """);
    }
}
