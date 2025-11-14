namespace LoyaltyCards.Domain.Entities;

/// <summary>
/// Лог подозрительной активности для Anti-Fraud системы
/// Конкурентное преимущество: защита от мошенников
/// </summary>
public class FraudDetectionLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string DeviceFingerprint { get; set; } = string.Empty;
    public string FraudType { get; set; } = string.Empty; // SuspiciousTransaction, MultipleAccounts, RapidTransactions, etc.
    public string Description { get; set; } = string.Empty;
    public int RiskScore { get; set; } // 0-100
    public string Severity { get; set; } = string.Empty; // Low, Medium, High, Critical
    public bool IsBlocked { get; set; }
    public string? BlockReason { get; set; }
    public Dictionary<string, object> DetectionData { get; set; } = new();
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedBy { get; set; }
    public string? ReviewNotes { get; set; }

    // Навигационные свойства
    public User? User { get; set; }
    public User? Reviewer { get; set; }
}
