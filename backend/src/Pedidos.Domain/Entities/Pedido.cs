using Pedidos.Domain.Common;
using Pedidos.Domain.Exceptions;
using Pedidos.Domain.ValueObjects;

namespace Pedidos.Domain.Entities;

public class Pedido : Entity, IAggregateRoot
{
    public const int TamanhoMaximoNomeCliente = 60;

    private readonly List<ItemPedido> _itens = [];

    private Pedido()
    {
    }

    private Pedido(string nomeCliente, Email emailCliente, DateTime dataCriacao, bool pago)
    {
        DefinirNomeCliente(nomeCliente);
        EmailCliente = emailCliente;
        DataCriacao = dataCriacao;
        Pago = pago;
    }

    public string NomeCliente { get; private set; } = string.Empty;

    public Email EmailCliente { get; private set; } = null!;

    public DateTime DataCriacao { get; private set; }

    public bool Pago { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    public decimal ValorTotal => _itens.Sum(item => item.Subtotal);

    public static Pedido Criar(string nomeCliente, string emailCliente, bool pago = false)
    {
        return new Pedido(nomeCliente, Email.Criar(emailCliente), DateTime.UtcNow, pago);
    }

    public void AdicionarItem(Produto produto, int quantidade)
    {
        ArgumentNullException.ThrowIfNull(produto);

        var itemExistente = _itens.FirstOrDefault(item => item.IdProduto == produto.Id);
        if (itemExistente is not null)
        {
            itemExistente.AlterarQuantidade(itemExistente.Quantidade + quantidade);
            return;
        }

        _itens.Add(ItemPedido.Criar(produto, quantidade));
    }

    public void LimparItens() => _itens.Clear();

    public void AtualizarDadosCliente(string nomeCliente, string emailCliente)
    {
        DefinirNomeCliente(nomeCliente);
        EmailCliente = Email.Criar(emailCliente);
    }

    public void DefinirPagamento(bool pago) => Pago = pago;

    public void GarantirConsistencia()
    {
        if (_itens.Count == 0)
        {
            throw new DomainException("O pedido deve conter ao menos um item.");
        }
    }

    private void DefinirNomeCliente(string nomeCliente)
    {
        if (string.IsNullOrWhiteSpace(nomeCliente))
        {
            throw new DomainException("O nome do cliente é obrigatório.");
        }

        if (nomeCliente.Length > TamanhoMaximoNomeCliente)
        {
            throw new DomainException($"O nome do cliente deve ter no máximo {TamanhoMaximoNomeCliente} caracteres.");
        }

        NomeCliente = nomeCliente.Trim();
    }
}
