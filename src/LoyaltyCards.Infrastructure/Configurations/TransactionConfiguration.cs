using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyCards.Infrastructure.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(t => t.Points)
            .HasPrecision(18, 2);

        builder.Property(t => t.Amount)
            .HasPrecision(18, 2);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.OrderId)
            .HasMaxLength(100);

        builder.Property(t => t.Metadata)
            .HasColumnType("jsonb");

        // Indexes
        builder.HasIndex(t => t.UserId);
        builder.HasIndex(t => t.LoyaltyCardId);
        builder.HasIndex(t => t.LoyaltyProgramId);
        builder.HasIndex(t => t.Type);
        builder.HasIndex(t => t.CreatedAt);
        builder.HasIndex(t => t.OrderId);
        builder.HasIndex(t => t.ProcessedByUserId);
    }
}
