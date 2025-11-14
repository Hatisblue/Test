namespace LoyaltyCards.Domain.Entities;

/// <summary>
/// Реферальная система - "Приведи друга"
/// Конкурентное преимущество для российского рынка!
/// </summary>
public class ReferralCode : BaseEntity
{
    public Guid UserId { get; set; }
    public string Code { get; set; } = string.Empty; // Уникальный код (например: IVAN2025)
    public int TimesUsed { get; set; }
    public int MaxUses { get; set; } = 100; // Лимит использований
    public decimal BonusPointsForReferrer { get; set; } = 500; // Бонус тому кто пригласил
    public decimal BonusPointsForReferred { get; set; } = 300; // Бонус новому пользователю
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Статистика
    public int TotalReferrals { get; set; }
    public decimal TotalBonusEarned { get; set; }

    // Навигационные свойства
    public User User { get; set; } = null!;
    public ICollection<ReferralUsage> Usages { get; set; } = new List<ReferralUsage>();
}

/// <summary>
/// Использование реферального кода
/// </summary>
public class ReferralUsage : BaseEntity
{
    public Guid ReferralCodeId { get; set; }
    public Guid ReferredUserId { get; set; } // Кто использовал код
    public decimal BonusAwarded { get; set; }
    public bool BonusClaimed { get; set; }
    public DateTime? BonusClaimedAt { get; set; }

    // Навигационные свойства
    public ReferralCode ReferralCode { get; set; } = null!;
    public User ReferredUser { get; set; } = null!;
}
