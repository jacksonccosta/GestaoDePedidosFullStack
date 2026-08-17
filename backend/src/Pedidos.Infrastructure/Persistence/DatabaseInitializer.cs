using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pedidos.Infrastructure.Configuration;

namespace Pedidos.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InicializarAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;

        if (context.Database.IsRelational())
        {
            if (options.AplicarMigrationsAoIniciar)
            {
                await context.Database.MigrateAsync(cancellationToken);
            }
        }
        else
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);
        }

        if (options.PopularDadosIniciais)
        {
            await DbSeeder.SeedAsync(context, cancellationToken);
        }
    }
}
