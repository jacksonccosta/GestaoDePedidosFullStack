namespace Pedidos.Application.Pedidos.Dtos;

public sealed record FiltroPedidosRequest
{
    public string? NomeCliente { get; init; }

    public bool? Pago { get; init; }

    public int Pagina { get; init; } = 1;

    public int TamanhoPagina { get; init; } = 10;
}
