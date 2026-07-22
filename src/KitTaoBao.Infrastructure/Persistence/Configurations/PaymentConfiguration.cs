using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.ConfigureBaseEntity();

        builder.Property(p => p.Amount).HasColumnType("decimal(18,2)");
        builder.Property(p => p.TransferContent).IsRequired().HasMaxLength(200);
        builder.Property(p => p.ScreenshotUrl).HasMaxLength(1000);
        builder.Property(p => p.ScreenshotPublicId).HasMaxLength(300);
        builder.Property(p => p.ConfirmedBy).HasMaxLength(200);
        builder.Property(p => p.VietQrUrl).HasMaxLength(1000);
        builder.Property(p => p.BankName).IsRequired().HasMaxLength(200);
        builder.Property(p => p.AccountNumber).IsRequired().HasMaxLength(50);
        builder.Property(p => p.AccountName).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Note).HasMaxLength(2000);

        builder.HasIndex(p => p.OrderId);
        builder.HasIndex(p => p.Status);
    }
}
