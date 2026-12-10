using Biblioteca.Domain;

namespace Biblioteca.Infrastructure;

public sealed class LivroRepository : ILivroRepository
{
    private readonly List<Livro> _livros = [];
    private readonly object _sync = new();
    private int _ultimoId;

    public IReadOnlyList<Livro> Listar()
    {
        lock (_sync)
        {
            return _livros.ToArray();
        }
    }

    public Livro? ObterPorId(int id)
    {
        lock (_sync)
        {
            return _livros.FirstOrDefault(livro => livro.Id == id);
        }
    }

    public RepositoryWriteResult Adicionar(DadosLivro dados)
    {
        lock (_sync)
        {
            if (ExisteChave(dados, ignorarId: null))
            {
                return new RepositoryWriteResult(RepositoryWriteStatus.Conflito);
            }

            int id = checked(_ultimoId + 1);
            var criado = new Livro(id, dados);
            _livros.Add(criado);
            _ultimoId = id;
            return new RepositoryWriteResult(RepositoryWriteStatus.Sucesso, criado);
        }
    }

    public RepositoryWriteResult Atualizar(int id, DadosLivro dados)
    {
        lock (_sync)
        {
            var indice = _livros.FindIndex(item => item.Id == id);
            if (indice < 0)
            {
                return new RepositoryWriteResult(RepositoryWriteStatus.NaoEncontrado);
            }

            if (ExisteChave(dados, id))
            {
                return new RepositoryWriteResult(RepositoryWriteStatus.Conflito);
            }

            var atualizado = new Livro(id, dados);
            _livros[indice] = atualizado;
            return new RepositoryWriteResult(RepositoryWriteStatus.Sucesso, atualizado);
        }
    }

    public bool Remover(int id)
    {
        lock (_sync)
        {
            var indice = _livros.FindIndex(livro => livro.Id == id);
            if (indice < 0)
            {
                return false;
            }

            _livros.RemoveAt(indice);
            return true;
        }
    }

    private bool ExisteChave(DadosLivro dados, int? ignorarId)
    {
        return _livros.Any(livro =>
            livro.Id != ignorarId && livro.Dados.TemMesmaChave(dados));
    }
}
