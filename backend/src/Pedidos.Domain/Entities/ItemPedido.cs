using Pedidos.Domain.Common;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Domain.Entities;

public class ItemPedido : Entity
{
    private ItemPedido()
    {
    }

    private ItemPedido(Produto produto, int quantidade)
    {
        ArgumentNullException.ThrowIfNull(produto);
        GarantirQuantidadeValida(quantidade);

        Produto = produto;
        IdProduto = produto.Id;
        Quantidade = quantidade;

        // O valor unitário é congelado no momento da inclusão para refletir o preço
        // efetivamente praticado no pedido, independente de alterações futuras no produto.
        ValorUnitario = produto.Valor;
    }

    public int IdPedido { get; private set; }

    public int IdProduto { get; private set; }

    public int Quantidade { get; private set; }

    public decimal ValorUnitario { get; private set; }

    public Produto? Produto { get; private set; }

    public decimal Subtotal => ValorUnitario * Quantidade;

    internal static ItemPedido Criar(Produto produto, int quantidade) => new(produto, quantidade);

    internal void AlterarQuantidade(int quantidade)
    {
        GarantirQuantidadeValida(quantidade);
        Quantidade = quantidade;
    }

    private static void GarantirQuantidadeValida(int quantidade)
    {
        if (quantidade <= 0)
        {
            throw new DomainException("A quantidade do item deve ser maior que zero.");
        }
    }
}
