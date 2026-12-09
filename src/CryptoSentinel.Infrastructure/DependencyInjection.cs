using CryptoSentinel.Infrastructure.BitcoinCore.Mappers;
using CryptoSentinel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoSentinel.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException(
                "Database connection string was not provided.",
                nameof(connectionString));
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddTransient<BitcoinCoreTransactionInputMapper>();
        services.AddTransient<BitcoinCoreTransactionOutputMapper>();
        services.AddTransient<BitcoinCoreTransactionMapper>();
        services.AddTransient<BitcoinCoreBlockMapper>();

        return services;
    }
}