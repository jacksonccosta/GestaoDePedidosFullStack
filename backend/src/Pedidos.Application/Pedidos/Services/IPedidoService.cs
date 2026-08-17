using Pedidos.Application.Common;
using Pedidos.Application.Pedidos.Dtos;

namespace Pedidos.Application.Pedidos.Services;

public interface IPedidoService
{
    Task<PaginacaoResponse<PedidoResponse>> ListarAsync(FiltroPedidosRequest filtro, CancellationToken cancellationToken = default);

    Task<PedidoResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PedidoResponse> CriarAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default);

    Task<PedidoResponse> AtualizarAsync(int id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default);

    Task RemoverAsync(int id, CancellationToken cancellationToken = default);
}
