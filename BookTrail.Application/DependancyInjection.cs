using Microsoft.Extensions.DependencyInjection;

namespace BookTrail.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services here
        // Example:
        // services.AddScoped<IBookService, BookService>();

        return services;
    }
}

