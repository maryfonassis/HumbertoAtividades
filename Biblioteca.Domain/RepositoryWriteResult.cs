namespace Biblioteca.Domain;

public enum RepositoryWriteStatus
{
    Sucesso,
    NaoEncontrado,
    Conflito
}

public sealed record RepositoryWriteResult(RepositoryWriteStatus Status, Livro? Livro = null);
