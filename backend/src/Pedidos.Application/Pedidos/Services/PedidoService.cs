using FluentValidation;
using FluentValidation.Results;
using Pedidos.Application.Common;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.Pedidos.Dtos;
using Pedidos.Application.Pedidos.Mapping;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Repositories;

namespace Pedidos.Application.Pedidos.Services;

public sealed class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProdutoRepository _produtoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CriarPedidoRequest> _criarValidator;
    private readonly IValidator<AtualizarPedidoRequest> _atualizarValidator;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IProdutoRepository produtoRepository,
        IUnitOfWork unitOfWork,
        IValidator<CriarPedidoRequest> criarValidator,
        IValidator<AtualizarPedidoRequest> atualizarValidator)
    {
        _pedidoRepository = pedidoRepository;
        _produtoRepository = produtoRepository;
        _unitOfWork = unitOfWork;
        _criarValidator = criarValidator;
        _atualizarValidator = atualizarValidator;
    }

    public async Task<PaginacaoResponse<PedidoResponse>> ListarAsync(
        FiltroPedidosRequest filtro,
        CancellationToken cancellationToken = default)
    {
        var filtroDominio = new PedidoFiltro
        {
            NomeCliente = filtro.NomeCliente,
            Pago = filtro.Pago,
            Pagina = filtro.Pagina,
            TamanhoPagina = filtro.TamanhoPagina,
        };

        var pagina = await _pedidoRepository.ListarAsync(filtroDominio, cancellationToken);

        return new PaginacaoResponse<PedidoResponse>
        {
            Itens = pagina.Itens.Select(pedido => pedido.ToResponse()).ToList(),
            Total = pagina.Total,
            Pagina = pagina.Pagina,
            TamanhoPagina = pagina.TamanhoPagina,
            TotalPaginas = pagina.TotalPaginas,
        };
    }

    public async Task<PedidoResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(id, cancellationToken)
            ?? throw NotFoundException.Para("Pedido", id);

        return pedido.ToResponse();
    }

    public async Task<PedidoResponse> CriarAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default)
    {
        await ValidarAsync(_criarValidator, request, cancellationToken);

        var produtos = await ObterProdutosValidadosAsync(request.Itens, cancellationToken);

        var pedido = Pedido.Criar(request.NomeCliente, request.EmailCliente, request.Pago);
        AdicionarItens(pedido, request.Itens, produtos);
        pedido.GarantirConsistencia();

        await _pedidoRepository.AdicionarAsync(pedido, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return pedido.ToResponse();
    }

    public async Task<PedidoResponse> AtualizarAsync(
        int id,
        AtualizarPedidoRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidarAsync(_atualizarValidator, request, cancellationToken);

        var pedido = await _pedidoRepository.ObterPorIdAsync(id, cancellationToken)
            ?? throw NotFoundException.Para("Pedido", id);

        var produtos = await ObterProdutosValidadosAsync(request.Itens, cancellationToken);

        pedido.AtualizarDadosCliente(request.NomeCliente, request.EmailCliente);
        pedido.DefinirPagamento(request.Pago);
        pedido.LimparItens();
        AdicionarItens(pedido, request.Itens, produtos);
        pedido.GarantirConsistencia();

        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return pedido.ToResponse();
    }

    public async Task RemoverAsync(int id, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(id, cancellationToken)
            ?? throw NotFoundException.Para("Pedido", id);

        _pedidoRepository.Remover(pedido);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private static void AdicionarItens(
        Pedido pedido,
        IReadOnlyList<ItemPedidoRequest> itens,
        IReadOnlyDictionary<int, Produto> produtos)
    {
        foreach (var item in itens)
        {
            pedido.AdicionarItem(produtos[item.IdProduto], item.Quantidade);
        }
    }

    private async Task<IReadOnlyDictionary<int, Produto>> ObterProdutosValidadosAsync(
        IReadOnlyList<ItemPedidoRequest> itens,
        CancellationToken cancellationToken)
    {
        var identificadores = itens.Select(item => item.IdProduto).Distinct().ToList();
        var produtos = await _produtoRepository.ObterPorIdsAsync(identificadores, cancellationToken);
        var mapa = produtos.ToDictionary(produto => produto.Id);

        var inexistentes = identificadores.Where(id => !mapa.ContainsKey(id)).ToList();
        if (inexistentes.Count > 0)
        {
            var falhas = inexistentes
                .Select(id => new ValidationFailure(nameof(CriarPedidoRequest.Itens), $"O produto {id} não foi encontrado."))
                .ToList();

            throw new ValidationException(falhas);
        }

        return mapa;
    }

    private static async Task ValidarAsync<T>(IValidator<T> validator, T instancia, CancellationToken cancellationToken)
    {
        var resultado = await validator.ValidateAsync(instancia, cancellationToken);
        if (!resultado.IsValid)
        {
            throw new ValidationException(resultado.Errors);
        }
    }
}
