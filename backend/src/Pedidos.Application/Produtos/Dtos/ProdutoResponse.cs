namespace Pedidos.Application.Produtos.Dtos;

public sealed record ProdutoResponse
{
    public int Id { get; init; }

    public string NomeProduto { get; init; } = string.Empty;

    public decimal Valor { get; init; }
}
