namespace LoyaltyCards.Application.DTOs.Wallet;

public class WalletPassDto
{
    public string PassUrl { get; set; } = string.Empty;
    public string PassType { get; set; } = string.Empty; // apple, google, samsung
    public byte[]? PassData { get; set; }
}

public class AddToWalletRequest
{
    public Guid LoyaltyCardId { get; set; }
    public string WalletType { get; set; } = string.Empty; // apple, google, samsung
}

public class AIRecommendationDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ActionText { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // spend, earn, expiring, challenge
    public decimal? Points { get; set; }
    public Guid? BusinessId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class GreenPointsDto
{
    public decimal TotalGreenPoints { get; set; }
    public decimal CO2Saved { get; set; }
    public int EcoFriendlyPurchases { get; set; }
    public string Level { get; set; } = string.Empty;
    public List<EcoAchievementDto> Achievements { get; set; } = new();
}

public class EcoAchievementDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public bool IsUnlocked { get; set; }
    public DateTime? UnlockedAt { get; set; }
}

public class GiftPointsRequest
{
    public Guid FromCardId { get; set; }
    public string ToUserEmail { get; set; } = string.Empty;
    public decimal Points { get; set; }
    public string Message { get; set; } = string.Empty;
}
