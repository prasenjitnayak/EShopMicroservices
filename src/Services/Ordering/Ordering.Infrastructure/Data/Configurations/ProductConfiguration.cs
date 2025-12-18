using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ordering.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasConversion(
                productID => productID.Value,
                dbId => ProductId.Of(dbId)
            );

        builder.Property(a => a.Name).HasMaxLength(100).IsRequired();
    }
}
