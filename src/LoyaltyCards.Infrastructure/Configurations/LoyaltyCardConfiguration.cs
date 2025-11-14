using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyCards.Infrastructure.Configurations;

public class LoyaltyCardConfiguration : IEntityTypeConfiguration<LoyaltyCard>
{
    public void Configure(EntityTypeBuilder<LoyaltyCard> builder)
    {
        builder.ToTable("LoyaltyCards");

        builder.HasKey(lc => lc.Id);

        builder.Property(lc => lc.CardNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(lc => lc.QRCode)
            .HasMaxLength(500);

        builder.Property(lc => lc.Barcode)
            .HasMaxLength(100);

        builder.Property(lc => lc.CurrentPoints)
            .HasPrecision(18, 2);

        builder.Property(lc => lc.TotalEarnedPoints)
            .HasPrecision(18, 2);

        builder.Property(lc => lc.TotalRedeemedPoints)
            .HasPrecision(18, 2);

        builder.Property(lc => lc.CurrentTier)
            .HasMaxLength(50);

        builder.Property(lc => lc.BlockReason)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(lc => lc.CardNumber)
            .IsUnique();

        builder.HasIndex(lc => lc.UserId);
        builder.HasIndex(lc => lc.LoyaltyProgramId);
        builder.HasIndex(lc => lc.IsActive);
        builder.HasIndex(lc => lc.QRCode);

        // Relationships
        builder.HasMany(lc => lc.Transactions)
            .WithOne(t => t.LoyaltyCard)
            .HasForeignKey(t => t.LoyaltyCardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
