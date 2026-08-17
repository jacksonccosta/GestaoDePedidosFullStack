using Pedidos.Domain.Common;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Domain.Entities;

public class Produto : Entity, IAggregateRoot
{
    public const int TamanhoMaximoNome = 20;

    private Produto()
    {
    }

    private Produto(string nomeProduto, decimal valor)
    {
        DefinirNome(nomeProduto);
        DefinirValor(valor);
    }

    public string NomeProduto { get; private set; } = string.Empty;

    public decimal Valor { get; private set; }

    public static Produto Criar(string nomeProduto, decimal valor) => new(nomeProduto, valor);

    public void Atualizar(string nomeProduto, decimal valor)
    {
        DefinirNome(nomeProduto);
        DefinirValor(valor);
    }

    private void DefinirNome(string nomeProduto)
    {
        if (string.IsNullOrWhiteSpace(nomeProduto))
        {
            throw new DomainException("O nome do produto é obrigatório.");
        }

        if (nomeProduto.Length > TamanhoMaximoNome)
        {
            throw new DomainException($"O nome do produto deve ter no máximo {TamanhoMaximoNome} caracteres.");
        }

        NomeProduto = nomeProduto.Trim();
    }

    private void DefinirValor(decimal valor)
    {
        if (valor <= 0)
        {
            throw new DomainException("O valor do produto deve ser maior que zero.");
        }

        Valor = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
    }
}
