using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Application.DTOs.Transaction;

public class TransactionDto
{
    public Guid Id { get; set; }
    public TransactionType Type { get; set; }
    public decimal Points { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateTransactionRequest
{
    public Guid LoyaltyCardId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? OrderId { get; set; }
}
