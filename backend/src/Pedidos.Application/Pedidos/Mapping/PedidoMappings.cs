using Pedidos.Application.Pedidos.Dtos;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Pedidos.Mapping;

public static class PedidoMappings
{
    public static PedidoResponse ToResponse(this Pedido pedido)
    {
        return new PedidoResponse
        {
            Id = pedido.Id,
            NomeCliente = pedido.NomeCliente,
            EmailCliente = pedido.EmailCliente.Endereco,
            Pago = pedido.Pago,
            ValorTotal = pedido.ValorTotal,
            ItensPedido = pedido.Itens.Select(item => item.ToResponse()).ToList(),
        };
    }

    public static ItemPedidoResponse ToResponse(this ItemPedido item)
    {
        return new ItemPedidoResponse
        {
            Id = item.Id,
            IdProduto = item.IdProduto,
            NomeProduto = item.Produto?.NomeProduto ?? string.Empty,
            ValorUnitario = item.ValorUnitario,
            Quantidade = item.Quantidade,
        };
    }
}
