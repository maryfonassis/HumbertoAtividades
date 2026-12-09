using System.Diagnostics.CodeAnalysis;

namespace Biblioteca.Domain;

public sealed class DadosLivro
{
    private DadosLivro(string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public string Titulo { get; }
    public string Autor { get; }
    public int AnoPublicacao { get; }
    public bool Disponivel { get; }

    public static bool TentarCriar(
        string? titulo, string? autor, int? anoPublicacao, bool? disponivel,
        [NotNullWhen(true)] out DadosLivro? dados, out string[] erros)
    {
        dados = null;
        var mensagens = new List<string>();
        var anoAtual = DateTime.Today.Year;

        if (string.IsNullOrWhiteSpace(titulo))
            mensagens.Add("Título é obrigatório e não pode conter apenas espaços.");
        if (string.IsNullOrWhiteSpace(autor))
            mensagens.Add("Autor é obrigatório e não pode conter apenas espaços.");
        if (anoPublicacao is null || anoPublicacao < 1 || anoPublicacao > anoAtual)
            mensagens.Add($"O ano de publicação deve estar entre 1 e {anoAtual}.");
        if (disponivel is null)
            mensagens.Add("Disponibilidade é obrigatória.");

        erros = [.. mensagens];
        if (erros.Length > 0)
            return false;

        dados = new DadosLivro(titulo!.Trim(), autor!.Trim(), anoPublicacao!.Value, disponivel!.Value);
        return true;
    }

    public bool TemMesmaChave(DadosLivro outro) =>
        string.Equals(Titulo, outro.Titulo, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(Autor, outro.Autor, StringComparison.OrdinalIgnoreCase);
}
