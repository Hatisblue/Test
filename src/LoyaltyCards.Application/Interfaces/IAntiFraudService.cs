using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Infrastructure.Services;

namespace LoyaltyCards.Application.Interfaces;

public interface IAntiFraudService
{
    Task<FraudCheckResult> CheckTransaction(Guid userId, decimal amount, string ipAddress, CancellationToken cancellationToken = default);
    Task<bool> CheckMultipleAccounts(string ipAddress, string deviceFingerprint, CancellationToken cancellationToken = default);
    Task<bool> CheckFailedLoginAttempts(string email, string ipAddress, CancellationToken cancellationToken = default);
    Task<List<FraudDetectionLog>> GetSuspiciousActivities(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
