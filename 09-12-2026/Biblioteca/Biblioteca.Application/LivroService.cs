using Biblioteca.Domain;

namespace Biblioteca.Application;

public sealed class LivroService(ILivroRepository repository)
{
    public OperationResult<LivroOutputDto> Criar(LivroInputDto input)
    {
        if (!DadosLivro.TentarCriar(input.Titulo, input.Autor, input.AnoPublicacao,
                input.Disponivel, out var dados, out var erros))
        {
            return OperationResult<LivroOutputDto>.Invalid(erros);
        }

        var result = repository.Adicionar(dados);
        return result.Status switch
        {
            RepositoryWriteStatus.Conflito => OperationResult<LivroOutputDto>.Conflict(
                "Já existe um livro com o mesmo título e autor."),
            RepositoryWriteStatus.Sucesso => OperationResult<LivroOutputDto>.Success(
                LivroOutputDto.FromDomain(result.Livro!)),
            _ => OperationResult<LivroOutputDto>.Invalid("Não foi possível cadastrar o livro.")
        };
    }

    public OperationResult<IReadOnlyList<LivroOutputDto>> Listar()
    {
        var livros = repository.Listar()
            .Select(LivroOutputDto.FromDomain)
            .ToArray();

        return OperationResult<IReadOnlyList<LivroOutputDto>>.Success(livros);
    }

    public OperationResult<LivroOutputDto> Obter(int id)
    {
        var livro = repository.ObterPorId(id);
        return livro is null
            ? OperationResult<LivroOutputDto>.NotFound()
            : OperationResult<LivroOutputDto>.Success(LivroOutputDto.FromDomain(livro));
    }

    public OperationResult<LivroOutputDto> Atualizar(int id, LivroInputDto input)
    {
        if (!DadosLivro.TentarCriar(input.Titulo, input.Autor, input.AnoPublicacao,
                input.Disponivel, out var dados, out var erros))
        {
            return OperationResult<LivroOutputDto>.Invalid(erros);
        }

        var result = repository.Atualizar(id, dados);
        return result.Status switch
        {
            RepositoryWriteStatus.NaoEncontrado => OperationResult<LivroOutputDto>.NotFound(),
            RepositoryWriteStatus.Conflito => OperationResult<LivroOutputDto>.Conflict(
                "Já existe outro livro com o mesmo título e autor."),
            RepositoryWriteStatus.Sucesso => OperationResult<LivroOutputDto>.Success(
                LivroOutputDto.FromDomain(result.Livro!)),
            _ => OperationResult<LivroOutputDto>.Invalid("Não foi possível atualizar o livro.")
        };
    }

    public OperationResult<bool> Excluir(int id)
    {
        return repository.Remover(id)
            ? OperationResult<bool>.Success(true)
            : OperationResult<bool>.NotFound();
    }
}
