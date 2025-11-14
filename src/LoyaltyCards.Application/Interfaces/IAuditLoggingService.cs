using LoyaltyCards.Domain.Entities;

namespace LoyaltyCards.Application.Interfaces;

public interface IAuditLoggingService
{
    Task LogAction(
        Guid? userId,
        string action,
        string entityType,
        Guid? entityId,
        string ipAddress,
        string userAgent,
        string requestPath,
        string requestMethod,
        int statusCode,
        object? oldValues = null,
        object? newValues = null,
        string? errorMessage = null,
        long durationMs = 0,
        CancellationToken cancellationToken = default);

    Task<List<AuditLog>> GetUserAuditTrail(Guid userId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    Task<List<AuditLog>> GetEntityAuditTrail(string entityType, Guid entityId, CancellationToken cancellationToken = default);
    Task<List<AuditLog>> GetFailedActions(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<Dictionary<string, int>> GetActionStatistics(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
