using FluentValidation;
using Pedidos.Application.Produtos.Dtos;
using Pedidos.Application.Produtos.Mapping;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Repositories;

namespace Pedidos.Application.Produtos.Services;

public sealed class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CriarProdutoRequest> _criarValidator;

    public ProdutoService(
        IProdutoRepository produtoRepository,
        IUnitOfWork unitOfWork,
        IValidator<CriarProdutoRequest> criarValidator)
    {
        _produtoRepository = produtoRepository;
        _unitOfWork = unitOfWork;
        _criarValidator = criarValidator;
    }

    public async Task<IReadOnlyList<ProdutoResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var produtos = await _produtoRepository.ListarAsync(cancellationToken);
        return produtos.Select(produto => produto.ToResponse()).ToList();
    }

    public async Task<ProdutoResponse> CriarAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default)
    {
        var resultado = await _criarValidator.ValidateAsync(request, cancellationToken);
        if (!resultado.IsValid)
        {
            throw new ValidationException(resultado.Errors);
        }

        var produto = Produto.Criar(request.NomeProduto, request.Valor);

        await _produtoRepository.AdicionarAsync(produto, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return produto.ToResponse();
    }
}
