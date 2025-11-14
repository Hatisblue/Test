using LoyaltyCards.Application.DTOs.LoyaltyCard;

namespace LoyaltyCards.Application.Interfaces;

public interface ILoyaltyCardService
{
    Task<LoyaltyCardDto> CreateLoyaltyCardAsync(CreateLoyaltyCardRequest request, Guid userId, CancellationToken cancellationToken = default);
    Task<LoyaltyCardDto?> GetLoyaltyCardByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LoyaltyCardDto>> GetUserLoyaltyCardsAsync(Guid userId, CancellationToken cancellationToken = default);
}
