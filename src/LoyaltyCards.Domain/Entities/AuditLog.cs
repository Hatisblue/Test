namespace LoyaltyCards.Domain.Entities;

/// <summary>
/// Audit Log для отслеживания всех операций в системе
/// Критично для безопасности и комплаенса
/// </summary>
public class AuditLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public string Action { get; set; } = string.Empty; // Login, CreateTransaction, etc.
    public string EntityType { get; set; } = string.Empty; // User, Transaction, LoyaltyCard
    public Guid? EntityId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string RequestPath { get; set; } = string.Empty;
    public string RequestMethod { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? OldValues { get; set; } // JSON
    public string? NewValues { get; set; } // JSON
    public string? ErrorMessage { get; set; }
    public long DurationMs { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();

    // Навигационные свойства
    public User? User { get; set; }
}
