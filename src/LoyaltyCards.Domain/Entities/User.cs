using LoyaltyCards.Domain.Common;
using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public bool IsEmailConfirmed { get; set; } = false;
    public bool IsPhoneConfirmed { get; set; } = false;
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public ICollection<LoyaltyCard> LoyaltyCards { get; set; } = new List<LoyaltyCard>();
    public ICollection<Business> OwnedBusinesses { get; set; } = new List<Business>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
