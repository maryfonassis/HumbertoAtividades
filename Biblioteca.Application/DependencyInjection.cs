using Microsoft.Extensions.DependencyInjection;

namespace Biblioteca.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddBibliotecaApplication(this IServiceCollection services)
    {
        services.AddScoped<LivroService>();
        return services;
    }
}
