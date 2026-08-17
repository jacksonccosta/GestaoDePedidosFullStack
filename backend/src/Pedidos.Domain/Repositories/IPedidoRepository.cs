using Pedidos.Domain.Entities;

namespace Pedidos.Domain.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PaginaResultado<Pedido>> ListarAsync(PedidoFiltro filtro, CancellationToken cancellationToken = default);

    Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default);

    void Remover(Pedido pedido);
}
