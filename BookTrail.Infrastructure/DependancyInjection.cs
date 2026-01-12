using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookTrail.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // Register DbContext, repositories, external services here
        // Example:
        // services.AddDbContext<BookTrailDbContext>(options =>
        //     options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        return services;
    }
}
