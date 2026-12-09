using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    Task<IEnumerable<Jogo>> ListarAsync();
    Task<Jogo?> BuscarAsync(int id);
    Task<IEnumerable<Jogo>> BuscarPorGeneroAsync(string genero);
    Task<IEnumerable<Jogo>> ListarAtivosAsync();
    Task<IEnumerable<Jogo>> BuscarPorFaixaDePrecoAsync(decimal minimo, decimal maximo);
    Task<bool> ExisteTituloAsync(string titulo, int? idIgnorado = null);
    Task<int> CadastrarAsync(Jogo jogo);
    Task<bool> AtualizarAsync(Jogo jogo);
    Task<bool> ExcluirAsync(int id);
}
