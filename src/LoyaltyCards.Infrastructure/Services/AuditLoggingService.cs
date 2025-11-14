using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LoyaltyCards.Infrastructure.Services;

/// <summary>
/// Сервис аудита всех операций в системе
/// Критично для безопасности и комплаенса с законодательством РФ
/// </summary>
public class AuditLoggingService : IAuditLoggingService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuditLoggingService> _logger;

    public AuditLoggingService(ApplicationDbContext context, ILogger<AuditLoggingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogAction(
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
        CancellationToken cancellationToken = default)
    {
        try
        {
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                RequestPath = requestPath,
                RequestMethod = requestMethod,
                StatusCode = statusCode,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                ErrorMessage = errorMessage,
                DurationMs = durationMs
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Не позволяем ошибке логирования сломать основную операцию
            _logger.LogError(ex, "Failed to write audit log for action {Action}", action);
        }
    }

    public async Task<List<AuditLog>> GetUserAuditTrail(Guid userId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
    {
        var query = _context.AuditLogs.Where(a => a.UserId == userId);

        if (from.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= to.Value);
        }

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(1000) // Лимит для производительности
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetEntityAuditTrail(string entityType, Guid entityId, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .Where(a => a.EntityType == entityType && a.EntityId == entityId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetFailedActions(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .Where(a => a.StatusCode >= 400 && a.CreatedAt >= from && a.CreatedAt <= to)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetActionStatistics(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .Where(a => a.CreatedAt >= from && a.CreatedAt <= to)
            .GroupBy(a => a.Action)
            .Select(g => new { Action = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Action, x => x.Count, cancellationToken);
    }
}
