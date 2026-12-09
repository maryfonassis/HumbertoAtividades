using Dapper;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public sealed class JogoRepository(DbContext context) : IJogoRepository
{
    public async Task<IEnumerable<Jogo>> ListarAsync()
    {
        using var connection = context.CreateConnection();
        return await connection.QueryAsync<Jogo>("SELECT * FROM Jogo ORDER BY Id");
    }

    public async Task<Jogo?> BuscarAsync(int id)
    {
        using var connection = context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Id = @Id", new { Id = id });
    }

    public async Task<IEnumerable<Jogo>> BuscarPorGeneroAsync(string genero)
    {
        using var connection = context.CreateConnection();
        return await connection.QueryAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Genero = @Genero ORDER BY Id", new { Genero = genero });
    }

    public async Task<IEnumerable<Jogo>> ListarAtivosAsync()
    {
        using var connection = context.CreateConnection();
        return await connection.QueryAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Ativo = @Ativo ORDER BY Id", new { Ativo = true });
    }

    public async Task<IEnumerable<Jogo>> BuscarPorFaixaDePrecoAsync(decimal minimo, decimal maximo)
    {
        using var connection = context.CreateConnection();
        return await connection.QueryAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Preco BETWEEN @Minimo AND @Maximo ORDER BY Id",
            new { Minimo = minimo, Maximo = maximo });
    }

    public async Task<bool> ExisteTituloAsync(string titulo, int? idIgnorado = null)
    {
        using var connection = context.CreateConnection();
        return await connection.ExecuteScalarAsync<bool>("""
            SELECT EXISTS (
                SELECT 1 FROM Jogo
                WHERE Titulo = @Titulo AND (@IdIgnorado IS NULL OR Id <> @IdIgnorado)
            )
            """, new { Titulo = titulo, IdIgnorado = idIgnorado });
    }

    public async Task<int> CadastrarAsync(Jogo jogo)
    {
        using var connection = context.CreateConnection();
        try
        {
            return await connection.QuerySingleAsync<int>("""
                INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
                VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo)
                RETURNING Id
                """, jogo);
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067)
        {
            throw new TituloDuplicadoException();
        }
    }

    public async Task<bool> AtualizarAsync(Jogo jogo)
    {
        using var connection = context.CreateConnection();
        try
        {
            return await connection.ExecuteAsync("""
                UPDATE Jogo
                SET Titulo = @Titulo, Genero = @Genero, AnoLancamento = @AnoLancamento,
                    Desenvolvedora = @Desenvolvedora, Preco = @Preco, Ativo = @Ativo
                WHERE Id = @Id
                """, jogo) > 0;
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067)
        {
            throw new TituloDuplicadoException();
        }
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        using var connection = context.CreateConnection();
        return await connection.ExecuteAsync(
            "DELETE FROM Jogo WHERE Id = @Id", new { Id = id }) > 0;
    }
}
