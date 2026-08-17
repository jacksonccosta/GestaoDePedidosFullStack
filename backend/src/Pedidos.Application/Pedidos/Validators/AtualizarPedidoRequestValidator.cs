using FluentValidation;
using Pedidos.Application.Pedidos.Dtos;
using Pedidos.Domain.Entities;
using Pedidos.Domain.ValueObjects;

namespace Pedidos.Application.Pedidos.Validators;

public sealed class AtualizarPedidoRequestValidator : AbstractValidator<AtualizarPedidoRequest>
{
    public AtualizarPedidoRequestValidator()
    {
        RuleFor(pedido => pedido.NomeCliente)
            .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
            .MaximumLength(Pedido.TamanhoMaximoNomeCliente);

        RuleFor(pedido => pedido.EmailCliente)
            .NotEmpty().WithMessage("O e-mail do cliente é obrigatório.")
            .MaximumLength(Email.TamanhoMaximo)
            .EmailAddress().WithMessage("O e-mail do cliente possui um formato inválido.");

        RuleFor(pedido => pedido.Itens)
            .NotEmpty().WithMessage("O pedido deve conter ao menos um item.");

        RuleForEach(pedido => pedido.Itens)
            .SetValidator(new ItemPedidoRequestValidator());
    }
}
