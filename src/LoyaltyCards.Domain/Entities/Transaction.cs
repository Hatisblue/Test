using LoyaltyCards.Domain.Common;
using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Domain.Entities;

public class Transaction : BaseEntity
{
    public TransactionType Type { get; set; }
    public decimal Points { get; set; }
    public decimal Amount { get; set; } // Сумма покупки в рублях
    public string Description { get; set; } = string.Empty;
    public string? OrderId { get; set; } // ID заказа в системе бизнеса

    // Metadata
    public string? Metadata { get; set; } // JSON с дополнительными данными

    // Expiration
    public DateTime? ExpiresAt { get; set; }

    // User
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Loyalty Card
    public Guid LoyaltyCardId { get; set; }
    public LoyaltyCard LoyaltyCard { get; set; } = null!;

    // Program
    public Guid LoyaltyProgramId { get; set; }
    public LoyaltyProgram LoyaltyProgram { get; set; } = null!;

    // Employee who processed (optional)
    public Guid? ProcessedByUserId { get; set; }
}
