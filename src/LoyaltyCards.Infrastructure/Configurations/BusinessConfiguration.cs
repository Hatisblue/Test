using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyCards.Infrastructure.Configurations;

public class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.ToTable("Businesses");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Description)
            .HasMaxLength(2000);

        builder.Property(b => b.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(b => b.Email)
            .HasMaxLength(256);

        builder.Property(b => b.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(b => b.Address)
            .HasMaxLength(500);

        builder.Property(b => b.City)
            .HasMaxLength(100);

        builder.Property(b => b.Country)
            .HasMaxLength(2);

        builder.Property(b => b.INN)
            .HasMaxLength(12);

        builder.Property(b => b.LegalName)
            .HasMaxLength(300);

        builder.Property(b => b.SubscriptionPlan)
            .HasMaxLength(50);

        builder.Property(b => b.Latitude)
            .HasPrecision(10, 7);

        builder.Property(b => b.Longitude)
            .HasPrecision(10, 7);

        // Indexes
        builder.HasIndex(b => b.Name);
        builder.HasIndex(b => b.Type);
        builder.HasIndex(b => b.OwnerId);
        builder.HasIndex(b => b.IsActive);
        builder.HasIndex(b => b.City);

        // Relationships
        builder.HasMany(b => b.LoyaltyPrograms)
            .WithOne(lp => lp.Business)
            .HasForeignKey(lp => lp.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.Payments)
            .WithOne(p => p.Business)
            .HasForeignKey(p => p.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
