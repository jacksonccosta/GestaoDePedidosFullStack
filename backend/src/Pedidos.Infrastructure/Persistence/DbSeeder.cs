using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Produtos.AnyAsync(cancellationToken))
        {
            return;
        }

        var produtos = new[]
        {
            Produto.Criar("Notebook", 4599.90m),
            Produto.Criar("Mouse sem fio", 129.90m),
            Produto.Criar("Teclado mecanico", 349.90m),
            Produto.Criar("Monitor 27 pol", 1899.00m),
            Produto.Criar("Headset", 299.90m),
            Produto.Criar("Webcam Full HD", 249.90m),
            Produto.Criar("SSD 1TB", 519.90m),
            Produto.Criar("Cadeira gamer", 1299.00m),
        };

        await context.Produtos.AddRangeAsync(produtos, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
