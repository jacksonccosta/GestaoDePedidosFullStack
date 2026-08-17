using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Repositories;

namespace Pedidos.Infrastructure.Persistence.Repositories;

public sealed class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context) => _context = context;

    public async Task<Produto?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Produtos.FirstOrDefaultAsync(produto => produto.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Produto>> ObterPorIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var identificadores = ids.Distinct().ToList();
        return await _context.Produtos
            .Where(produto => identificadores.Contains(produto.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Produto>> ListarAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Produtos
            .AsNoTracking()
            .OrderBy(produto => produto.NomeProduto)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default)
    {
        await _context.Produtos.AddAsync(produto, cancellationToken);
    }
}
