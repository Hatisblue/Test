using LoyaltyCards.Domain.Common;
using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Domain.Entities;

public class Business : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BusinessType Type { get; set; }
    public string LogoUrl { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;

    // Contact Information
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;

    // Address
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = "RU";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    // Business Details
    public string INN { get; set; } = string.Empty; // ИНН для РФ
    public string LegalName { get; set; } = string.Empty;
    public bool IsVerified { get; set; } = false;
    public bool IsActive { get; set; } = true;

    // Subscription
    public DateTime? SubscriptionExpiresAt { get; set; }
    public string SubscriptionPlan { get; set; } = "Free";

    // Owner
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    // Navigation properties
    public ICollection<LoyaltyProgram> LoyaltyPrograms { get; set; } = new List<LoyaltyProgram>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
