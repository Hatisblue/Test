using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyCards.Infrastructure.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Property(p => p.Currency)
            .HasMaxLength(3);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(p => p.Provider)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(p => p.ProviderPaymentId)
            .HasMaxLength(100);

        builder.Property(p => p.ProviderResponse)
            .HasColumnType("jsonb");

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.Purpose)
            .HasMaxLength(100);

        builder.Property(p => p.SubscriptionPlan)
            .HasMaxLength(50);

        // Indexes
        builder.HasIndex(p => p.BusinessId);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.Provider);
        builder.HasIndex(p => p.ProviderPaymentId);
        builder.HasIndex(p => p.CreatedAt);
    }
}
