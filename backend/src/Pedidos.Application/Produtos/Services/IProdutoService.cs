using Pedidos.Application.Produtos.Dtos;

namespace Pedidos.Application.Produtos.Services;

public interface IProdutoService
{
    Task<IReadOnlyList<ProdutoResponse>> ListarAsync(CancellationToken cancellationToken = default);

    Task<ProdutoResponse> CriarAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default);
}
