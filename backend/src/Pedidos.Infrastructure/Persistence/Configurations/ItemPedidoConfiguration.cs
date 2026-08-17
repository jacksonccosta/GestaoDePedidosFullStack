using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Persistence.Configurations;

public sealed class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("ItensPedido");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id)
            .ValueGeneratedOnAdd();

        builder.Property(item => item.IdPedido)
            .IsRequired();

        builder.Property(item => item.IdProduto)
            .IsRequired();

        builder.Property(item => item.Quantidade)
            .IsRequired();

        builder.Property(item => item.ValorUnitario)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.HasOne(item => item.Produto)
            .WithMany()
            .HasForeignKey(item => item.IdProduto)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(item => new { item.IdPedido, item.IdProduto })
            .IsUnique();

        builder.Ignore(item => item.Subtotal);
    }
}
