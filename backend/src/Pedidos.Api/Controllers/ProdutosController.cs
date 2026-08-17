using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.Produtos.Dtos;
using Pedidos.Application.Produtos.Services;

namespace Pedidos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService) => _produtoService = produtoService;

    /// <summary>Lista os produtos disponíveis para composição de pedidos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProdutoResponse>>> Listar(CancellationToken cancellationToken)
    {
        var produtos = await _produtoService.ListarAsync(cancellationToken);
        return Ok(produtos);
    }

    /// <summary>Cadastra um novo produto.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProdutoResponse>> Criar(
        [FromBody] CriarProdutoRequest request,
        CancellationToken cancellationToken)
    {
        var produto = await _produtoService.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Listar), new { id = produto.Id }, produto);
    }
}
