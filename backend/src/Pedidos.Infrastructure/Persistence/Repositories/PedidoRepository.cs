using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Repositories;

namespace Pedidos.Infrastructure.Persistence.Repositories;

public sealed class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;

    public PedidoRepository(AppDbContext context) => _context = context;

    public async Task<Pedido?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .ThenInclude(item => item.Produto)
            .FirstOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);
    }

    public async Task<PaginaResultado<Pedido>> ListarAsync(PedidoFiltro filtro, CancellationToken cancellationToken = default)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .Include(pedido => pedido.Itens)
            .ThenInclude(item => item.Produto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.NomeCliente))
        {
            var termo = filtro.NomeCliente.Trim().ToLower();
            query = query.Where(pedido => pedido.NomeCliente.ToLower().Contains(termo));
        }

        if (filtro.Pago is not null)
        {
            query = query.Where(pedido => pedido.Pago == filtro.Pago);
        }

        var total = await query.CountAsync(cancellationToken);

        var itens = await query
            .OrderByDescending(pedido => pedido.DataCriacao)
            .ThenByDescending(pedido => pedido.Id)
            .Skip(filtro.QuantidadeParaPular)
            .Take(filtro.TamanhoPagina)
            .ToListAsync(cancellationToken);

        return new PaginaResultado<Pedido>(itens, total, filtro.Pagina, filtro.TamanhoPagina);
    }

    public async Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        await _context.Pedidos.AddAsync(pedido, cancellationToken);
    }

    public void Remover(Pedido pedido) => _context.Pedidos.Remove(pedido);
}
