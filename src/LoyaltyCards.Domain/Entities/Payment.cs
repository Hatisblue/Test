using LoyaltyCards.Domain.Common;
using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Domain.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "RUB";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public PaymentProvider Provider { get; set; }

    // Provider Details
    public string ProviderPaymentId { get; set; } = string.Empty; // ID в системе провайдера
    public string? ProviderResponse { get; set; } // JSON ответ от провайдера

    // Payment Details
    public string Description { get; set; } = string.Empty;
    public string Purpose { get; set; } = "Subscription"; // Subscription, TopUp, etc.

    // Subscription
    public string? SubscriptionPlan { get; set; }
    public DateTime? SubscriptionStartDate { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }

    // Business
    public Guid BusinessId { get; set; }
    public Business Business { get; set; } = null!;

    // Dates
    public DateTime? PaidAt { get; set; }
    public DateTime? RefundedAt { get; set; }
}
