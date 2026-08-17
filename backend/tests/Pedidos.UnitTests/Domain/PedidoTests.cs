using Pedidos.Domain.Entities;
using Pedidos.Domain.Exceptions;
using Pedidos.UnitTests.Common;
using Shouldly;

namespace Pedidos.UnitTests.Domain;

public class PedidoTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveIniciarSemItens()
    {
        var pedido = Pedido.Criar("Ana Souza", "ana@teste.com");

        pedido.NomeCliente.ShouldBe("Ana Souza");
        pedido.EmailCliente.Endereco.ShouldBe("ana@teste.com");
        pedido.Itens.ShouldBeEmpty();
        pedido.ValorTotal.ShouldBe(0m);
    }

    [Fact]
    public void AdicionarItem_DeveCongelarOValorUnitarioDoProduto()
    {
        var produto = Produto.Criar("Notebook", 4599.90m).ComId(1);
        var pedido = Pedido.Criar("Ana", "ana@teste.com");

        pedido.AdicionarItem(produto, 2);

        var item = pedido.Itens.ShouldHaveSingleItem();
        item.ValorUnitario.ShouldBe(4599.90m);
        item.Subtotal.ShouldBe(9199.80m);
    }

    [Fact]
    public void AdicionarItem_QuandoProdutoMudaDePreco_ItemMantemPrecoPraticado()
    {
        var produto = Produto.Criar("Notebook", 100m).ComId(1);
        var pedido = Pedido.Criar("Ana", "ana@teste.com");
        pedido.AdicionarItem(produto, 1);

        produto.Atualizar("Notebook", 250m);

        pedido.Itens.Single().ValorUnitario.ShouldBe(100m);
        pedido.ValorTotal.ShouldBe(100m);
    }

    [Fact]
    public void ValorTotal_DeveSomarOsSubtotaisDeCadaItem()
    {
        var notebook = Produto.Criar("Notebook", 1000m).ComId(1);
        var mouse = Produto.Criar("Mouse", 50m).ComId(2);
        var pedido = Pedido.Criar("Ana", "ana@teste.com");

        pedido.AdicionarItem(notebook, 1);
        pedido.AdicionarItem(mouse, 3);

        pedido.ValorTotal.ShouldBe(1150m);
    }

    [Fact]
    public void AdicionarItem_ComProdutoJaPresente_DeveAgruparQuantidade()
    {
        var produto = Produto.Criar("Mouse", 50m).ComId(2);
        var pedido = Pedido.Criar("Ana", "ana@teste.com");

        pedido.AdicionarItem(produto, 1);
        pedido.AdicionarItem(produto, 2);

        var item = pedido.Itens.ShouldHaveSingleItem();
        item.Quantidade.ShouldBe(3);
        item.Subtotal.ShouldBe(150m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AdicionarItem_ComQuantidadeInvalida_DeveLancarDomainException(int quantidade)
    {
        var produto = Produto.Criar("Mouse", 50m).ComId(2);
        var pedido = Pedido.Criar("Ana", "ana@teste.com");

        Should.Throw<DomainException>(() => pedido.AdicionarItem(produto, quantidade));
    }

    [Fact]
    public void Criar_ComEmailInvalido_DeveLancarDomainException()
    {
        Should.Throw<DomainException>(() => Pedido.Criar("Ana", "email-invalido"));
    }

    [Fact]
    public void Criar_ComNomeClienteVazio_DeveLancarDomainException()
    {
        Should.Throw<DomainException>(() => Pedido.Criar("  ", "ana@teste.com"));
    }

    [Fact]
    public void GarantirConsistencia_SemItens_DeveLancarDomainException()
    {
        var pedido = Pedido.Criar("Ana", "ana@teste.com");

        Should.Throw<DomainException>(pedido.GarantirConsistencia);
    }
}
