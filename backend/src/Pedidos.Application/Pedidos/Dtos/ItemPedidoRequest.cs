namespace Pedidos.Application.Pedidos.Dtos;

public sealed record ItemPedidoRequest
{
    public int IdProduto { get; init; }

    public int Quantidade { get; init; }
}
