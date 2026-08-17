using System.Text.RegularExpressions;
using Pedidos.Domain.Common;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Domain.ValueObjects;

public sealed partial class Email : ValueObject
{
    public const int TamanhoMaximo = 60;

    private Email(string endereco) => Endereco = endereco;

    public string Endereco { get; }

    public static Email Criar(string? endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
        {
            throw new DomainException("O e-mail do cliente é obrigatório.");
        }

        var normalizado = endereco.Trim();

        if (normalizado.Length > TamanhoMaximo)
        {
            throw new DomainException($"O e-mail do cliente deve ter no máximo {TamanhoMaximo} caracteres.");
        }

        if (!EmailRegex().IsMatch(normalizado))
        {
            throw new DomainException($"O e-mail '{normalizado}' possui um formato inválido.");
        }

        return new Email(normalizado);
    }

    public override string ToString() => Endereco;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Endereco.ToLowerInvariant();
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();
}
