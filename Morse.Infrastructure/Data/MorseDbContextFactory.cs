using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Morse.Infrastructure.Data;

public static class MorseDbContextFactory
{
    public static IServiceCollection AddMorseDatabase(this IServiceCollection services, string provider, string connectionString)
    {
        services.AddDbContext<MorseDbContext>(options =>
        {
            switch (provider.ToLowerInvariant())
            {
                case "mssql":
                    options.UseSqlServer(connectionString);
                    break;
                case "sqlite":
                    options.UseSqlite(connectionString);
                    break;
                default:
                    throw new ArgumentException($"Unsupported database provider: {provider}");
            }
        });

        return services;
    }
}
