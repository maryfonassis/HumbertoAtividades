using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoService
{
    Task<IEnumerable<Jogo>> ListarAsync();
    Task<Jogo?> BuscarAsync(int id);
    Task<IEnumerable<Jogo>> BuscarPorGeneroAsync(string genero);
    Task<IEnumerable<Jogo>> ListarAtivosAsync();
    Task<IEnumerable<Jogo>> BuscarPorFaixaDePrecoAsync(decimal minimo, decimal maximo);
    Task<Jogo> CadastrarAsync(Jogo jogo);
    Task<bool> AtualizarAsync(int id, Jogo jogo);
    Task<bool> ExcluirAsync(int id);
}
