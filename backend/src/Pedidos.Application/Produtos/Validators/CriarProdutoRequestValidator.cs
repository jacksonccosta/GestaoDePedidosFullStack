using FluentValidation;
using Pedidos.Application.Produtos.Dtos;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Produtos.Validators;

public sealed class CriarProdutoRequestValidator : AbstractValidator<CriarProdutoRequest>
{
    public CriarProdutoRequestValidator()
    {
        RuleFor(produto => produto.NomeProduto)
            .NotEmpty().WithMessage("O nome do produto é obrigatório.")
            .MaximumLength(Produto.TamanhoMaximoNome);

        RuleFor(produto => produto.Valor)
            .GreaterThan(0).WithMessage("O valor do produto deve ser maior que zero.");
    }
}
