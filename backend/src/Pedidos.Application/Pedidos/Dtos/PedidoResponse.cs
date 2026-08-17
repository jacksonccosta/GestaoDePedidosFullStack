namespace Pedidos.Application.Pedidos.Dtos;

public sealed record PedidoResponse
{
    public int Id { get; init; }

    public string NomeCliente { get; init; } = string.Empty;

    public string EmailCliente { get; init; } = string.Empty;

    public bool Pago { get; init; }

    public decimal ValorTotal { get; init; }

    public IReadOnlyList<ItemPedidoResponse> ItensPedido { get; init; } = [];
}
