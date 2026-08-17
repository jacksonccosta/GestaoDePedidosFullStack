using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Pedidos.Api.Controllers;
using Pedidos.Application.Common;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.Pedidos.Dtos;
using Pedidos.Application.Pedidos.Services;
using Shouldly;

namespace Pedidos.UnitTests.Api;

public class PedidosControllerTests
{
    private readonly Mock<IPedidoService> _pedidoService = new();
    private readonly PedidosController _controller;

    public PedidosControllerTests() => _controller = new PedidosController(_pedidoService.Object);

    [Fact]
    public async Task Listar_DeveRetornar200ComOResultadoPaginado()
    {
        var pagina = new PaginacaoResponse<PedidoResponse>
        {
            Itens = [new PedidoResponse { Id = 1, NomeCliente = "Ana" }],
            Total = 1,
            Pagina = 1,
            TamanhoPagina = 10,
            TotalPaginas = 1,
        };

        _pedidoService
            .Setup(service => service.ListarAsync(It.IsAny<FiltroPedidosRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagina);

        var resposta = await _controller.Listar(new FiltroPedidosRequest(), CancellationToken.None);

        var ok = resposta.Result.ShouldBeOfType<OkObjectResult>();
        ok.StatusCode.ShouldBe(StatusCodes.Status200OK);
        ok.Value.ShouldBe(pagina);
    }

    [Fact]
    public async Task ObterPedidoPorId_QuandoExiste_DeveRetornar200ComOPedido()
    {
        var pedido = new PedidoResponse { Id = 5, NomeCliente = "Ana", ValorTotal = 200m };
        _pedidoService
            .Setup(service => service.ObterPorIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var resposta = await _controller.ObterPedidoPorId(5, CancellationToken.None);

        var ok = resposta.Result.ShouldBeOfType<OkObjectResult>();
        ok.Value.ShouldBe(pedido);
    }

    [Fact]
    public async Task ObterPedidoPorId_QuandoNaoExiste_DevePropagarNotFoundException()
    {
        _pedidoService
            .Setup(service => service.ObterPorIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(NotFoundException.Para("Pedido", 99));

        await Should.ThrowAsync<NotFoundException>(() => _controller.ObterPedidoPorId(99, CancellationToken.None));
    }

    [Fact]
    public async Task Criar_DeveRetornarCreatedAtRouteApontandoParaOPedido()
    {
        var pedido = new PedidoResponse { Id = 15, NomeCliente = "Ana" };
        _pedidoService
            .Setup(service => service.CriarAsync(It.IsAny<CriarPedidoRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var resposta = await _controller.Criar(new CriarPedidoRequest(), CancellationToken.None);

        var created = resposta.Result.ShouldBeOfType<CreatedAtRouteResult>();
        created.StatusCode.ShouldBe(StatusCodes.Status201Created);
        created.RouteValues!["id"].ShouldBe(15);
        created.Value.ShouldBe(pedido);
    }

    [Fact]
    public async Task Remover_DeveRetornar204NoContent()
    {
        _pedidoService
            .Setup(service => service.RemoverAsync(3, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resposta = await _controller.Remover(3, CancellationToken.None);

        resposta.ShouldBeOfType<NoContentResult>();
    }
}
