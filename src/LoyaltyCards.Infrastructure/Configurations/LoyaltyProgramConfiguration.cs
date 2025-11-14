using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyCards.Infrastructure.Configurations;

public class LoyaltyProgramConfiguration : IEntityTypeConfiguration<LoyaltyProgram>
{
    public void Configure(EntityTypeBuilder<LoyaltyProgram> builder)
    {
        builder.ToTable("LoyaltyPrograms");

        builder.HasKey(lp => lp.Id);

        builder.Property(lp => lp.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(lp => lp.Description)
            .HasMaxLength(2000);

        builder.Property(lp => lp.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(lp => lp.PointsPerRuble)
            .HasPrecision(10, 2);

        builder.Property(lp => lp.RublesPerPoint)
            .HasPrecision(10, 2);

        builder.Property(lp => lp.CashbackPercent)
            .HasPrecision(5, 2);

        builder.Property(lp => lp.DiscountPercent)
            .HasPrecision(5, 2);

        builder.Property(lp => lp.MaxPointsPerTransaction)
            .HasPrecision(10, 2);

        builder.Property(lp => lp.MaxRedeemPerTransaction)
            .HasPrecision(10, 2);

        builder.Property(lp => lp.WelcomeBonusPoints)
            .HasPrecision(10, 2);

        builder.Property(lp => lp.TierSettings)
            .HasColumnType("jsonb");

        // Indexes
        builder.HasIndex(lp => lp.BusinessId);
        builder.HasIndex(lp => lp.IsActive);
        builder.HasIndex(lp => lp.Type);

        // Relationships
        builder.HasMany(lp => lp.LoyaltyCards)
            .WithOne(lc => lc.LoyaltyProgram)
            .HasForeignKey(lc => lc.LoyaltyProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(lp => lp.Transactions)
            .WithOne(t => t.LoyaltyProgram)
            .HasForeignKey(t => t.LoyaltyProgramId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
