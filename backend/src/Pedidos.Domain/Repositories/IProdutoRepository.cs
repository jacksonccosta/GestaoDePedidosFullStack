using Pedidos.Domain.Entities;

namespace Pedidos.Domain.Repositories;

public interface IProdutoRepository
{
    Task<Produto?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Produto>> ObterPorIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Produto>> ListarAsync(CancellationToken cancellationToken = default);

    Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default);
}
