using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Infrastructure.Services;

namespace LoyaltyCards.Application.Interfaces;

public interface IReferralService
{
    Task<ReferralCode> CreateReferralCode(Guid userId, CancellationToken cancellationToken = default);
    Task<ReferralUsageResult> UseReferralCode(string code, Guid newUserId, CancellationToken cancellationToken = default);
    Task<ReferralCode?> GetUserReferralCode(Guid userId, CancellationToken cancellationToken = default);
    Task<ReferralStatistics> GetReferralStatistics(Guid userId, CancellationToken cancellationToken = default);
}
