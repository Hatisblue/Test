using LoyaltyCards.Domain.Common;
using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Domain.Entities;

public class LoyaltyProgram : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public LoyaltyProgramType Type { get; set; }

    // Program Settings
    public decimal PointsPerRuble { get; set; } = 1; // Сколько баллов за 1 рубль
    public decimal RublesPerPoint { get; set; } = 1; // Сколько рублей за 1 балл при списании
    public decimal CashbackPercent { get; set; } = 0; // Процент кешбэка
    public decimal DiscountPercent { get; set; } = 0; // Процент скидки

    // Limits
    public decimal? MaxPointsPerTransaction { get; set; }
    public decimal? MaxRedeemPerTransaction { get; set; }
    public int? PointsExpirationDays { get; set; } // Срок действия баллов

    // Tiers (для многоуровневых программ)
    public string? TierSettings { get; set; } // JSON с настройками уровней

    // Welcome bonus
    public decimal WelcomeBonusPoints { get; set; } = 0;

    // Status
    public bool IsActive { get; set; } = true;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Business
    public Guid BusinessId { get; set; }
    public Business Business { get; set; } = null!;

    // Navigation properties
    public ICollection<LoyaltyCard> LoyaltyCards { get; set; } = new List<LoyaltyCard>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
