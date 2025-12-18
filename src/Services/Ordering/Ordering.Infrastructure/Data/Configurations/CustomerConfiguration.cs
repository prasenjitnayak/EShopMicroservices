using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ordering.Infrastructure.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(c => c.Id).HasConversion(
            customerId => customerId.Value,
            dbId => CustomerId.Of(dbId)
        );

        builder.Property(a => a.Name).HasMaxLength(100).IsRequired();

        builder.Property(a => a.Email).HasMaxLength(100);
        builder.HasIndex(a => a.Email).IsUnique();
    }
}
