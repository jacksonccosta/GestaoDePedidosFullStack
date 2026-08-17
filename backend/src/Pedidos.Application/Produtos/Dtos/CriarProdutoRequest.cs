namespace Pedidos.Application.Produtos.Dtos;

public sealed record CriarProdutoRequest
{
    public string NomeProduto { get; init; } = string.Empty;

    public decimal Valor { get; init; }
}
