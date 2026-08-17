using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;
using Pedidos.Domain.ValueObjects;

namespace Pedidos.Infrastructure.Persistence.Configurations;

public sealed class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedido");

        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.Id)
            .ValueGeneratedOnAdd();

        builder.Property(pedido => pedido.NomeCliente)
            .HasColumnType("varchar(60)")
            .IsRequired();

        builder.Property(pedido => pedido.EmailCliente)
            .HasConversion(
                email => email.Endereco,
                valor => Email.Criar(valor))
            .HasColumnName("EmailCliente")
            .HasColumnType("varchar(60)")
            .IsRequired();

        builder.Property(pedido => pedido.DataCriacao)
            .HasColumnType("datetime")
            .IsRequired();

        builder.Property(pedido => pedido.Pago)
            .HasColumnType("bit")
            .IsRequired();

        builder.Ignore(pedido => pedido.ValorTotal);

        builder.HasMany(pedido => pedido.Itens)
            .WithOne()
            .HasForeignKey(item => item.IdPedido)
            .OnDelete(DeleteBehavior.Cascade);

        var itensNavigation = builder.Metadata.FindNavigation(nameof(Pedido.Itens))!;
        itensNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
