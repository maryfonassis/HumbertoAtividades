using Biblioteca.Domain;

namespace Biblioteca.Application;

public sealed class LivroService(ILivroRepository repository)
{
    public OperationResult<LivroOutputDto> Criar(LivroInputDto input)
    {
        var validation = Validar(input);
        if (validation is not null)
        {
            return validation;
        }

        var livro = new Livro(
            0,
            input.Titulo!.Trim(),
            input.Autor!.Trim(),
            input.AnoPublicacao!.Value,
            input.Disponivel!.Value);

        var result = repository.Adicionar(livro);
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
        var validation = Validar(input);
        if (validation is not null)
        {
            return validation;
        }

        var livro = new Livro(
            id,
            input.Titulo!.Trim(),
            input.Autor!.Trim(),
            input.AnoPublicacao!.Value,
            input.Disponivel!.Value);

        var result = repository.Atualizar(livro);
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

    private static OperationResult<LivroOutputDto>? Validar(LivroInputDto input)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(input.Titulo))
        {
            erros.Add("Titulo é obrigatório e não pode conter apenas espaços.");
        }

        if (string.IsNullOrWhiteSpace(input.Autor))
        {
            erros.Add("Autor é obrigatório e não pode conter apenas espaços.");
        }

        var anoAtual = DateTime.Now.Year;
        if (input.AnoPublicacao is null || input.AnoPublicacao < 1 || input.AnoPublicacao > anoAtual)
        {
            erros.Add($"AnoPublicacao deve estar entre 1 e {anoAtual}.");
        }

        if (input.Disponivel is null)
        {
            erros.Add("Disponivel é obrigatório e deve ser true ou false.");
        }

        return erros.Count == 0
            ? null
            : OperationResult<LivroOutputDto>.Invalid([.. erros]);
    }
}
