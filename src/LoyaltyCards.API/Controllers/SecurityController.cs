using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SecurityController : ControllerBase
{
    private readonly IAuditLoggingService _auditService;
    private readonly IAntiFraudService _fraudService;
    private readonly ILogger<SecurityController> _logger;

    public SecurityController(
        IAuditLoggingService auditService,
        IAntiFraudService fraudService,
        ILogger<SecurityController> logger)
    {
        _auditService = auditService;
        _fraudService = fraudService;
        _logger = logger;
    }

    /// <summary>
    /// 📜 Получить историю действий пользователя (Audit Trail)
    /// </summary>
    [HttpGet("audit-trail")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAuditTrail(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Недействительный токен" });
        }

        try
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            var logs = await _auditService.GetUserAuditTrail(userId, fromDate, toDate, cancellationToken);

            var result = logs.Select(l => new
            {
                l.Id,
                l.Action,
                l.EntityType,
                l.IpAddress,
                l.RequestPath,
                l.RequestMethod,
                l.StatusCode,
                l.CreatedAt,
                l.DurationMs
            }).ToList();

            return Ok(new
            {
                total = result.Count,
                from = fromDate,
                to = toDate,
                logs = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit trail for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении истории действий" });
        }
    }

    /// <summary>
    /// 🛡️ Получить статистику безопасности аккаунта
    /// </summary>
    [HttpGet("account-security")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAccountSecurity(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Недействительный токен" });
        }

        try
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            var logs = await _auditService.GetUserAuditTrail(userId, last30Days, null, cancellationToken);

            var uniqueIps = logs
                .Where(l => !string.IsNullOrEmpty(l.IpAddress))
                .Select(l => l.IpAddress)
                .Distinct()
                .Count();

            var failedLogins = logs
                .Count(l => l.Action == "FailedLogin");

            var successfulLogins = logs
                .Count(l => l.Action == "Login" && l.StatusCode == 200);

            var recentActivity = logs
                .OrderByDescending(l => l.CreatedAt)
                .Take(10)
                .Select(l => new
                {
                    action = l.Action,
                    ipAddress = l.IpAddress,
                    timestamp = l.CreatedAt,
                    userAgent = l.UserAgent?.Length > 100 ? l.UserAgent.Substring(0, 100) + "..." : l.UserAgent
                })
                .ToList();

            return Ok(new
            {
                accountAge = "30 дней", // Можно рассчитать из даты создания пользователя
                uniqueIpsUsed = uniqueIps,
                failedLoginAttempts = failedLogins,
                successfulLogins = successfulLogins,
                totalActions = logs.Count,
                recentActivity,
                securityScore = CalculateSecurityScore(uniqueIps, failedLogins),
                recommendations = GetSecurityRecommendations(uniqueIps, failedLogins)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving security info for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении информации о безопасности" });
        }
    }

    /// <summary>
    /// ⚠️ Проверить транзакцию на мошенничество (Admin only)
    /// </summary>
    [HttpPost("check-fraud")]
    [Authorize(Roles = "SuperAdmin,BusinessOwner")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> CheckFraud(
        [FromBody] FraudCheckRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var result = await _fraudService.CheckTransaction(
                request.UserId,
                request.Amount,
                ipAddress,
                cancellationToken);

            return Ok(new
            {
                isLegitimate = result.IsLegitimate,
                riskScore = result.RiskScore,
                severity = result.Severity,
                risks = result.Risks,
                recommendation = result.IsLegitimate
                    ? "Транзакция выглядит легитимной"
                    : "ВНИМАНИЕ: Высокий риск мошенничества!"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking fraud");
            return StatusCode(500, new { message = "Ошибка при проверке на мошенничество" });
        }
    }

    /// <summary>
    /// 📊 Подозрительная активность (Admin only)
    /// </summary>
    [HttpGet("suspicious-activities")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetSuspiciousActivities(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        try
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-7);
            var toDate = to ?? DateTime.UtcNow;

            var activities = await _fraudService.GetSuspiciousActivities(fromDate, toDate, cancellationToken);

            var result = activities.Select(a => new
            {
                a.Id,
                a.UserId,
                a.IpAddress,
                a.FraudType,
                a.Description,
                a.RiskScore,
                a.Severity,
                a.IsBlocked,
                a.CreatedAt
            }).ToList();

            return Ok(new
            {
                total = result.Count,
                from = fromDate,
                to = toDate,
                activities = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving suspicious activities");
            return StatusCode(500, new { message = "Ошибка при получении подозрительной активности" });
        }
    }

    private int CalculateSecurityScore(int uniqueIps, int failedLogins)
    {
        var score = 100;

        // Снижаем score за подозрительную активность
        if (uniqueIps > 5) score -= 10;
        if (uniqueIps > 10) score -= 20;

        if (failedLogins > 3) score -= 15;
        if (failedLogins > 10) score -= 30;

        return Math.Max(0, score);
    }

    private List<string> GetSecurityRecommendations(int uniqueIps, int failedLogins)
    {
        var recommendations = new List<string>();

        if (uniqueIps > 5)
        {
            recommendations.Add("⚠️ Обнаружен вход с множества IP адресов. Используйте двухфакторную аутентификацию.");
        }

        if (failedLogins > 3)
        {
            recommendations.Add("🔒 Зафиксированы неудачные попытки входа. Рекомендуем сменить пароль.");
        }

        if (recommendations.Count == 0)
        {
            recommendations.Add("✅ Аккаунт в безопасности. Продолжайте следовать рекомендациям по безопасности.");
        }

        return recommendations;
    }
}

public class FraudCheckRequest
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
}
