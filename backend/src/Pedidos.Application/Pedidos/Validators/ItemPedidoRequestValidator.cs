using FluentValidation;
using Pedidos.Application.Pedidos.Dtos;

namespace Pedidos.Application.Pedidos.Validators;

public sealed class ItemPedidoRequestValidator : AbstractValidator<ItemPedidoRequest>
{
    public ItemPedidoRequestValidator()
    {
        RuleFor(item => item.IdProduto)
            .GreaterThan(0)
            .WithMessage("O identificador do produto deve ser informado.");

        RuleFor(item => item.Quantidade)
            .GreaterThan(0)
            .WithMessage("A quantidade do item deve ser maior que zero.");
    }
}
