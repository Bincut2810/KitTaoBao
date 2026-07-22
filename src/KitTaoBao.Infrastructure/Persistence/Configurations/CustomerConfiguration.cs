using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.ConfigureBaseEntity();

        builder.Property(c => c.FullName).IsRequired().HasMaxLength(200);
        builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Email).HasMaxLength(200);
        builder.Property(c => c.Province).IsRequired().HasMaxLength(150);
        builder.Property(c => c.District).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Ward).IsRequired().HasMaxLength(150);
        builder.Property(c => c.DetailedAddress).IsRequired().HasMaxLength(500);

        builder.HasIndex(c => c.PhoneNumber);
        builder.HasIndex(c => c.Email);
    }
}
