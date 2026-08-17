namespace Pedidos.Application.Pedidos.Dtos;

public sealed record AtualizarPedidoRequest
{
    public string NomeCliente { get; init; } = string.Empty;

    public string EmailCliente { get; init; } = string.Empty;

    public bool Pago { get; init; }

    public IReadOnlyList<ItemPedidoRequest> Itens { get; init; } = [];
}
