using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Pedidos.Application.Pedidos.Services;
using Pedidos.Application.Produtos.Services;

namespace Pedidos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly(), includeInternalTypes: true);

        services.AddScoped<IPedidoService, PedidoService>();
        services.AddScoped<IProdutoService, ProdutoService>();

        return services;
    }
}
