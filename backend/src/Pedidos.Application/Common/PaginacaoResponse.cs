namespace Pedidos.Application.Common;

public sealed record PaginacaoResponse<T>
{
    public IReadOnlyList<T> Itens { get; init; } = [];

    public int Total { get; init; }

    public int Pagina { get; init; }

    public int TamanhoPagina { get; init; }

    public int TotalPaginas { get; init; }
}
