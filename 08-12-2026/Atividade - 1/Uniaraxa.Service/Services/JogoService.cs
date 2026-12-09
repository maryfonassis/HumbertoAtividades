using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public sealed class JogoService(IJogoRepository repository) : IJogoService
{
    public Task<IEnumerable<Jogo>> ListarAsync() => repository.ListarAsync();
    public Task<Jogo?> BuscarAsync(int id) => repository.BuscarAsync(id);
    public Task<IEnumerable<Jogo>> BuscarPorGeneroAsync(string genero) => repository.BuscarPorGeneroAsync(genero);
    public Task<IEnumerable<Jogo>> ListarAtivosAsync() => repository.ListarAtivosAsync();

    public Task<IEnumerable<Jogo>> BuscarPorFaixaDePrecoAsync(decimal minimo, decimal maximo)
    {
        if (minimo > maximo)
            throw new ArgumentException("O preço mínimo deve ser menor ou igual ao preço máximo.");

        return repository.BuscarPorFaixaDePrecoAsync(minimo, maximo);
    }

    public async Task<Jogo> CadastrarAsync(Jogo jogo)
    {
        if (await repository.ExisteTituloAsync(jogo.Titulo))
            throw new TituloDuplicadoException();

        jogo.Id = await repository.CadastrarAsync(jogo);
        return jogo;
    }

    public async Task<bool> AtualizarAsync(int id, Jogo jogo)
    {
        if (await repository.BuscarAsync(id) is null)
            return false;

        if (await repository.ExisteTituloAsync(jogo.Titulo, id))
            throw new TituloDuplicadoException();

        jogo.Id = id;
        return await repository.AtualizarAsync(jogo);
    }

    public Task<bool> ExcluirAsync(int id) => repository.ExcluirAsync(id);
}
