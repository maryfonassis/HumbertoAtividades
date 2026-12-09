namespace Uniaraxa.Domain.Entities;

public sealed class TituloDuplicadoException()
    : Exception("Já existe um jogo com esse título.")
{
}
