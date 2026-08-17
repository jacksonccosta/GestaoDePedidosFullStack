using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Persistence.Configurations;

public sealed class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produto");

        builder.HasKey(produto => produto.Id);

        builder.Property(produto => produto.Id)
            .ValueGeneratedOnAdd();

        builder.Property(produto => produto.NomeProduto)
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(produto => produto.Valor)
            .HasColumnType("decimal(10,2)")
            .IsRequired();
    }
}
