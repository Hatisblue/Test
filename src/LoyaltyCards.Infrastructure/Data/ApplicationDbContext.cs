using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace LoyaltyCards.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<LoyaltyProgram> LoyaltyPrograms => Set<LoyaltyProgram>();
    public DbSet<LoyaltyCard> LoyaltyCards => Set<LoyaltyCard>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Payment> Payments => Set<Payment>();

    // Безопасность и конкурентные преимущества
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<FraudDetectionLog> FraudDetectionLogs => Set<FraudDetectionLog>();
    public DbSet<ReferralCode> ReferralCodes => Set<ReferralCode>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Применяем все конфигурации из текущей сборки
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Global query filters для Soft Delete
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Business>().HasQueryFilter(b => !b.IsDeleted);
        modelBuilder.Entity<LoyaltyProgram>().HasQueryFilter(lp => !lp.IsDeleted);
        modelBuilder.Entity<LoyaltyCard>().HasQueryFilter(lc => !lc.IsDeleted);
        modelBuilder.Entity<Transaction>().HasQueryFilter(t => !t.IsDeleted);
        modelBuilder.Entity<Payment>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<AuditLog>().HasQueryFilter(a => !a.IsDeleted);
        modelBuilder.Entity<FraudDetectionLog>().HasQueryFilter(f => !f.IsDeleted);
        modelBuilder.Entity<ReferralCode>().HasQueryFilter(r => !r.IsDeleted);
        modelBuilder.Entity<RefreshToken>().HasQueryFilter(rt => !rt.IsDeleted);

        // Индексы для производительности
        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => new { a.UserId, a.CreatedAt });
        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => new { a.EntityType, a.EntityId });
        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => a.IpAddress);

        modelBuilder.Entity<FraudDetectionLog>()
            .HasIndex(f => new { f.UserId, f.RiskScore });
        modelBuilder.Entity<FraudDetectionLog>()
            .HasIndex(f => f.IpAddress);

        modelBuilder.Entity<ReferralCode>()
            .HasIndex(r => r.Code)
            .IsUnique();

        modelBuilder.Entity<RefreshToken>()
            .HasIndex(rt => rt.Token)
            .IsUnique();
        modelBuilder.Entity<RefreshToken>()
            .HasIndex(rt => new { rt.UserId, rt.IsRevoked });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Автоматически обновляем UpdatedAt
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.Entity is Domain.Common.BaseEntity entity)
            {
                entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
