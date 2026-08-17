using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.Common;
using Pedidos.Application.Pedidos.Dtos;
using Pedidos.Application.Pedidos.Services;

namespace Pedidos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService) => _pedidoService = pedidoService;

    /// <summary>Lista os pedidos de forma paginada, com filtros opcionais por cliente e situação de pagamento.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginacaoResponse<PedidoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginacaoResponse<PedidoResponse>>> Listar(
        [FromQuery] FiltroPedidosRequest filtro,
        CancellationToken cancellationToken)
    {
        var resultado = await _pedidoService.ListarAsync(filtro, cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Obtém os detalhes de um pedido pelo seu identificador.</summary>
    [HttpGet("{id:int}", Name = nameof(ObterPedidoPorId))]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoResponse>> ObterPedidoPorId(int id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoService.ObterPorIdAsync(id, cancellationToken);
        return Ok(pedido);
    }

    /// <summary>Cria um novo pedido a partir dos itens informados.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PedidoResponse>> Criar(
        [FromBody] CriarPedidoRequest request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoService.CriarAsync(request, cancellationToken);
        return CreatedAtRoute(nameof(ObterPedidoPorId), new { id = pedido.Id }, pedido);
    }

    /// <summary>Atualiza os dados e os itens de um pedido existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PedidoResponse>> Atualizar(
        int id,
        [FromBody] AtualizarPedidoRequest request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoService.AtualizarAsync(id, request, cancellationToken);
        return Ok(pedido);
    }

    /// <summary>Remove um pedido pelo seu identificador.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id, CancellationToken cancellationToken)
    {
        await _pedidoService.RemoverAsync(id, cancellationToken);
        return NoContent();
    }
}
