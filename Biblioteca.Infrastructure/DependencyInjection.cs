using Biblioteca.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Biblioteca.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBibliotecaInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ILivroRepository, LivroRepository>();
        return services;
    }
}
