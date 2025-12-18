using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ordering.Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(a => a.Id).HasConversion(
                orderItemId => orderItemId.Value,
                dbId => OrderItemId.Of(dbId)
            );

        builder.HasOne<Product>()
                .WithMany()
                .HasForeignKey(x => x.ProductId);

        builder.Property(a => a.Quantity).IsRequired();

        builder.Property(a => a.Price).IsRequired();
    }
}
