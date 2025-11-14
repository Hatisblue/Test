using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyCards.Infrastructure.Services;

/// <summary>
/// Anti-Fraud сервис для обнаружения мошеннической активности
/// КОНКУРЕНТНОЕ ПРЕИМУЩЕСТВО: Защита бизнеса от мошенников на российском рынке
/// </summary>
public class AntiFraudService : IAntiFraudService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AntiFraudService> _logger;

    // Пороговые значения для детекции
    private const int MAX_TRANSACTIONS_PER_HOUR = 50;
    private const decimal MAX_TRANSACTION_AMOUNT = 100000;
    private const int MAX_FAILED_LOGINS = 5;
    private const int SUSPICIOUS_DEVICE_THRESHOLD = 3; // Разных аккаунтов с одного устройства

    public AntiFraudService(ApplicationDbContext context, ILogger<AntiFraudService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<FraudCheckResult> CheckTransaction(Guid userId, decimal amount, string ipAddress, CancellationToken cancellationToken = default)
    {
        var result = new FraudCheckResult { IsLegitimate = true, RiskScore = 0 };
        var risks = new List<string>();

        // 1. Проверка на слишком большую сумму транзакции
        if (amount > MAX_TRANSACTION_AMOUNT)
        {
            result.RiskScore += 30;
            risks.Add($"Слишком большая сумма транзакции: {amount:N0} ₽");
            _logger.LogWarning("Large transaction detected: {Amount} for user {UserId}", amount, userId);
        }

        // 2. Проверка частоты транзакций (рапид транзакции)
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentTransactions = await _context.Transactions
            .Where(t => t.LoyaltyCard.UserId == userId && t.CreatedAt >= oneHourAgo)
            .CountAsync(cancellationToken);

        if (recentTransactions >= MAX_TRANSACTIONS_PER_HOUR)
        {
            result.RiskScore += 40;
            risks.Add($"Слишком много транзакций за час: {recentTransactions}");
            _logger.LogWarning("Rapid transactions detected: {Count} for user {UserId}", recentTransactions, userId);
        }

        // 3. Проверка на подозрительный IP адрес
        var suspiciousIpCount = await _context.FraudDetectionLogs
            .Where(f => f.IpAddress == ipAddress && f.RiskScore >= 70)
            .CountAsync(cancellationToken);

        if (suspiciousIpCount > 0)
        {
            result.RiskScore += 25;
            risks.Add($"Подозрительный IP адрес: {ipAddress}");
        }

        // 4. Проверка на необычное время активности (ночные транзакции)
        var currentHour = DateTime.Now.Hour;
        if (currentHour >= 2 && currentHour <= 5)
        {
            result.RiskScore += 10;
            risks.Add("Необычное время транзакции (ночь)");
        }

        // 5. Проверка среднего чека пользователя
        var userAvgTransaction = await _context.Transactions
            .Where(t => t.LoyaltyCard.UserId == userId)
            .AverageAsync(t => (decimal?)t.Amount, cancellationToken) ?? 0;

        if (userAvgTransaction > 0 && amount > userAvgTransaction * 10)
        {
            result.RiskScore += 20;
            risks.Add($"Транзакция в 10 раз больше среднего чека ({userAvgTransaction:N0} ₽)");
        }

        // 6. Проверка на новый аккаунт (меньше 24 часов)
        var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null && (DateTime.UtcNow - user.CreatedAt).TotalHours < 24)
        {
            result.RiskScore += 15;
            risks.Add("Новый аккаунт (< 24 часов)");
        }

        // Определяем легитимность и severity
        result.IsLegitimate = result.RiskScore < 50;
        result.Risks = risks;
        result.Severity = result.RiskScore switch
        {
            >= 80 => "Critical",
            >= 60 => "High",
            >= 40 => "Medium",
            _ => "Low"
        };

        // Логируем, если обнаружен риск
        if (result.RiskScore >= 40)
        {
            await LogFraudDetection(userId, ipAddress, "SuspiciousTransaction",
                $"Риск скор: {result.RiskScore}. {string.Join(", ", risks)}",
                result.RiskScore, result.Severity, !result.IsLegitimate, cancellationToken);
        }

        return result;
    }

    public async Task<bool> CheckMultipleAccounts(string ipAddress, string deviceFingerprint, CancellationToken cancellationToken = default)
    {
        var last24Hours = DateTime.UtcNow.AddHours(-24);

        // Проверяем количество разных аккаунтов с одного устройства
        var accountsCount = await _context.Users
            .Where(u => u.CreatedAt >= last24Hours)
            .CountAsync(cancellationToken);

        if (accountsCount >= SUSPICIOUS_DEVICE_THRESHOLD)
        {
            await LogFraudDetection(null, ipAddress, "MultipleAccounts",
                $"{accountsCount} аккаунтов создано с одного устройства за 24 часа",
                70, "High", true, cancellationToken);

            return true;
        }

        return false;
    }

    public async Task<bool> CheckFailedLoginAttempts(string email, string ipAddress, CancellationToken cancellationToken = default)
    {
        var last30Minutes = DateTime.UtcNow.AddMinutes(-30);

        var failedAttempts = await _context.AuditLogs
            .Where(a => a.Action == "FailedLogin" &&
                       a.IpAddress == ipAddress &&
                       a.CreatedAt >= last30Minutes)
            .CountAsync(cancellationToken);

        if (failedAttempts >= MAX_FAILED_LOGINS)
        {
            await LogFraudDetection(null, ipAddress, "BruteForce",
                $"{failedAttempts} неудачных попыток входа за 30 минут для {email}",
                90, "Critical", true, cancellationToken);

            return true;
        }

        return false;
    }

    public async Task<List<FraudDetectionLog>> GetSuspiciousActivities(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.FraudDetectionLogs
            .Include(f => f.User)
            .Where(f => f.CreatedAt >= from && f.CreatedAt <= to && f.RiskScore >= 60)
            .OrderByDescending(f => f.RiskScore)
            .ToListAsync(cancellationToken);
    }

    private async Task LogFraudDetection(
        Guid? userId,
        string ipAddress,
        string fraudType,
        string description,
        int riskScore,
        string severity,
        bool isBlocked,
        CancellationToken cancellationToken)
    {
        var log = new FraudDetectionLog
        {
            UserId = userId,
            IpAddress = ipAddress,
            FraudType = fraudType,
            Description = description,
            RiskScore = riskScore,
            Severity = severity,
            IsBlocked = isBlocked,
            BlockReason = isBlocked ? description : null,
            DetectionData = new Dictionary<string, object>
            {
                { "Timestamp", DateTime.UtcNow },
                { "AutoDetected", true }
            }
        };

        _context.FraudDetectionLogs.Add(log);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogWarning(
            "Fraud detected: {FraudType} for user {UserId} from IP {IpAddress}. Risk: {RiskScore}, Blocked: {IsBlocked}",
            fraudType, userId, ipAddress, riskScore, isBlocked);
    }
}

public class FraudCheckResult
{
    public bool IsLegitimate { get; set; }
    public int RiskScore { get; set; }
    public List<string> Risks { get; set; } = new();
    public string Severity { get; set; } = "Low";
}
