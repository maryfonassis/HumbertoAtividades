namespace Biblioteca.Application;

public enum OperationStatus
{
    Sucesso,
    NaoEncontrado,
    Conflito,
    DadosInvalidos
}

public sealed record OperationResult<T>(
    OperationStatus Status,
    T? Value = default,
    IReadOnlyList<string>? Errors = null)
{
    public static OperationResult<T> Success(T value) => new(OperationStatus.Sucesso, value);

    public static OperationResult<T> NotFound() => new(OperationStatus.NaoEncontrado);

    public static OperationResult<T> Conflict(string error) =>
        new(OperationStatus.Conflito, Errors: [error]);

    public static OperationResult<T> Invalid(params string[] errors) =>
        new(OperationStatus.DadosInvalidos, Errors: errors);
}
