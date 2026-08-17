namespace Pedidos.Domain.Repositories;

public class PaginaResultado<T>
{
    public PaginaResultado(IReadOnlyList<T> itens, int total, int pagina, int tamanhoPagina)
    {
        Itens = itens;
        Total = total;
        Pagina = pagina;
        TamanhoPagina = tamanhoPagina;
    }

    public IReadOnlyList<T> Itens { get; }

    public int Total { get; }

    public int Pagina { get; }

    public int TamanhoPagina { get; }

    public int TotalPaginas => TamanhoPagina == 0
        ? 0
        : (int)Math.Ceiling(Total / (double)TamanhoPagina);
}
