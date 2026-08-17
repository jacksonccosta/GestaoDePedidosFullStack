using FluentValidation;
using Moq;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.Pedidos.Dtos;
using Pedidos.Application.Pedidos.Services;
using Pedidos.Application.Pedidos.Validators;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Repositories;
using Pedidos.UnitTests.Common;
using Shouldly;

namespace Pedidos.UnitTests.Application;

public class PedidoServiceTests
{
    private readonly Mock<IPedidoRepository> _pedidoRepository = new();
    private readonly Mock<IProdutoRepository> _produtoRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly PedidoService _service;

    public PedidoServiceTests()
    {
        _service = new PedidoService(
            _pedidoRepository.Object,
            _produtoRepository.Object,
            _unitOfWork.Object,
            new CriarPedidoRequestValidator(),
            new AtualizarPedidoRequestValidator());
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarPedidosPaginadosNoFormatoDeResposta()
    {
        var pedido = ConstruirPedidoComItem(pedidoId: 10, produtoId: 1, valor: 100m, quantidade: 2);
        var pagina = new PaginaResultado<Pedido>([pedido], total: 1, pagina: 1, tamanhoPagina: 10);

        _pedidoRepository
            .Setup(repository => repository.ListarAsync(It.IsAny<PedidoFiltro>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagina);

        var resultado = await _service.ListarAsync(new FiltroPedidosRequest());

        resultado.Total.ShouldBe(1);
        resultado.TotalPaginas.ShouldBe(1);
        var dto = resultado.Itens.ShouldHaveSingleItem();
        dto.Id.ShouldBe(10);
        dto.NomeCliente.ShouldBe("Ana");
        dto.ValorTotal.ShouldBe(200m);
        var item = dto.ItensPedido.ShouldHaveSingleItem();
        item.NomeProduto.ShouldBe("Notebook");
        item.ValorUnitario.ShouldBe(100m);
        item.Quantidade.ShouldBe(2);
    }

    [Fact]
    public async Task ListarAsync_DevePropagarOsFiltrosParaORepositorio()
    {
        PedidoFiltro? filtroCapturado = null;
        _pedidoRepository
            .Setup(repository => repository.ListarAsync(It.IsAny<PedidoFiltro>(), It.IsAny<CancellationToken>()))
            .Callback<PedidoFiltro, CancellationToken>((filtro, _) => filtroCapturado = filtro)
            .ReturnsAsync(new PaginaResultado<Pedido>([], 0, 1, 10));

        await _service.ListarAsync(new FiltroPedidosRequest
        {
            NomeCliente = "Ana",
            Pago = true,
            Pagina = 2,
            TamanhoPagina = 5,
        });

        filtroCapturado.ShouldNotBeNull();
        filtroCapturado!.NomeCliente.ShouldBe("Ana");
        filtroCapturado.Pago.ShouldBe(true);
        filtroCapturado.Pagina.ShouldBe(2);
        filtroCapturado.TamanhoPagina.ShouldBe(5);
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoOPedidoExiste_DeveRetornarOFormatoDeResposta()
    {
        var pedido = ConstruirPedidoComItem(pedidoId: 7, produtoId: 3, valor: 250m, quantidade: 4);

        _pedidoRepository
            .Setup(repository => repository.ObterPorIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var resultado = await _service.ObterPorIdAsync(7);

        resultado.Id.ShouldBe(7);
        resultado.ValorTotal.ShouldBe(1000m);
        resultado.ItensPedido.ShouldHaveSingleItem().ValorUnitario.ShouldBe(250m);
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoOPedidoNaoExiste_DeveLancarNotFoundException()
    {
        _pedidoRepository
            .Setup(repository => repository.ObterPorIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.ObterPorIdAsync(999));
    }

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DevePersistirERetornarOPedido()
    {
        var produto = Produto.Criar("Notebook", 100m).ComId(1);
        _produtoRepository
            .Setup(repository => repository.ObterPorIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([produto]);

        var request = new CriarPedidoRequest
        {
            NomeCliente = "Ana",
            EmailCliente = "ana@teste.com",
            Pago = false,
            Itens = [new ItemPedidoRequest { IdProduto = 1, Quantidade = 2 }],
        };

        var resultado = await _service.CriarAsync(request);

        resultado.NomeCliente.ShouldBe("Ana");
        resultado.ValorTotal.ShouldBe(200m);
        resultado.ItensPedido.ShouldHaveSingleItem().ValorUnitario.ShouldBe(100m);

        _pedidoRepository.Verify(
            repository => repository.AdicionarAsync(It.IsAny<Pedido>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CriarAsync_SemItens_DeveLancarValidationExceptionENaoPersistir()
    {
        var request = new CriarPedidoRequest
        {
            NomeCliente = "Ana",
            EmailCliente = "ana@teste.com",
            Itens = [],
        };

        await Should.ThrowAsync<ValidationException>(() => _service.CriarAsync(request));

        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CriarAsync_ComEmailInvalido_DeveLancarValidationException()
    {
        var request = new CriarPedidoRequest
        {
            NomeCliente = "Ana",
            EmailCliente = "email-invalido",
            Itens = [new ItemPedidoRequest { IdProduto = 1, Quantidade = 1 }],
        };

        await Should.ThrowAsync<ValidationException>(() => _service.CriarAsync(request));
    }

    [Fact]
    public async Task CriarAsync_ComProdutoInexistente_DeveLancarValidationException()
    {
        _produtoRepository
            .Setup(repository => repository.ObterPorIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var request = new CriarPedidoRequest
        {
            NomeCliente = "Ana",
            EmailCliente = "ana@teste.com",
            Itens = [new ItemPedidoRequest { IdProduto = 42, Quantidade = 1 }],
        };

        await Should.ThrowAsync<ValidationException>(() => _service.CriarAsync(request));

        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RemoverAsync_QuandoOPedidoNaoExiste_DeveLancarNotFoundException()
    {
        _pedidoRepository
            .Setup(repository => repository.ObterPorIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.RemoverAsync(123));
    }

    private static Pedido ConstruirPedidoComItem(int pedidoId, int produtoId, decimal valor, int quantidade)
    {
        var produto = Produto.Criar("Notebook", valor).ComId(produtoId);
        var pedido = Pedido.Criar("Ana", "ana@teste.com", pago: true);
        pedido.AdicionarItem(produto, quantidade);
        return pedido.ComId(pedidoId);
    }
}
