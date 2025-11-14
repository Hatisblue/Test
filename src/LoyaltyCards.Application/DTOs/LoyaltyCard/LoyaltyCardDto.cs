namespace LoyaltyCards.Application.DTOs.LoyaltyCard;

public class LoyaltyCardDto
{
    public Guid Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string QRCode { get; set; } = string.Empty;
    public decimal CurrentPoints { get; set; }
    public decimal TotalEarnedPoints { get; set; }
    public decimal TotalRedeemedPoints { get; set; }
    public string CurrentTier { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public BusinessInfo Business { get; set; } = null!;
}

public class BusinessInfo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
}

public class CreateLoyaltyCardRequest
{
    public Guid LoyaltyProgramId { get; set; }
}
