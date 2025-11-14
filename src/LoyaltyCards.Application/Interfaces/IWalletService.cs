using LoyaltyCards.Application.DTOs.Wallet;

namespace LoyaltyCards.Application.Interfaces;

public interface IWalletService
{
    Task<WalletPassDto> GenerateAppleWalletPass(Guid cardId, CancellationToken cancellationToken = default);
    Task<WalletPassDto> GenerateGoogleWalletPass(Guid cardId, CancellationToken cancellationToken = default);
}

public interface IAIRecommendationService
{
    Task<List<AIRecommendationDto>> GetSmartRecommendations(Guid userId, CancellationToken cancellationToken = default);
}

public interface IGreenPointsService
{
    Task<GreenPointsDto> GetGreenPoints(Guid userId, CancellationToken cancellationToken = default);
    Task<decimal> CalculateGreenBonus(Guid transactionId, CancellationToken cancellationToken = default);
}
