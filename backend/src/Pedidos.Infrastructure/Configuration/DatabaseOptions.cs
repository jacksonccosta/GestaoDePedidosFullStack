namespace Pedidos.Infrastructure.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public string Provider { get; set; } = "InMemory";

    public string InMemoryDatabaseName { get; set; } = "PedidosDb";

    public bool AplicarMigrationsAoIniciar { get; set; } = true;

    public bool PopularDadosIniciais { get; set; } = true;
}
