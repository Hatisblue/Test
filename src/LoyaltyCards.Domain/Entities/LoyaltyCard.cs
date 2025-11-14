using LoyaltyCards.Domain.Common;

namespace LoyaltyCards.Domain.Entities;

public class LoyaltyCard : BaseEntity
{
    public string CardNumber { get; set; } = string.Empty; // Уникальный номер карты
    public string QRCode { get; set; } = string.Empty; // QR код для сканирования
    public string Barcode { get; set; } = string.Empty; // Баркод

    // Points
    public decimal CurrentPoints { get; set; } = 0;
    public decimal TotalEarnedPoints { get; set; } = 0;
    public decimal TotalRedeemedPoints { get; set; } = 0;

    // Tier/Level
    public string CurrentTier { get; set; } = "Bronze";
    public int TierLevel { get; set; } = 1;

    // Status
    public bool IsActive { get; set; } = true;
    public bool IsBlocked { get; set; } = false;
    public string? BlockReason { get; set; }

    // Dates
    public DateTime? LastUsedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    // User
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Program
    public Guid LoyaltyProgramId { get; set; }
    public LoyaltyProgram LoyaltyProgram { get; set; } = null!;

    // Navigation properties
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
