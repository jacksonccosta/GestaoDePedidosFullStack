using Pedidos.Application.Produtos.Dtos;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Produtos.Mapping;

public static class ProdutoMappings
{
    public static ProdutoResponse ToResponse(this Produto produto)
    {
        return new ProdutoResponse
        {
            Id = produto.Id,
            NomeProduto = produto.NomeProduto,
            Valor = produto.Valor,
        };
    }
}
