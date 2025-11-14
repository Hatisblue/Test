using LoyaltyCards.Application.DTOs.Wallet;
using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GreenPointsController : ControllerBase
{
    private readonly IGreenPointsService _greenPointsService;
    private readonly ILogger<GreenPointsController> _logger;

    public GreenPointsController(
        IGreenPointsService greenPointsService,
        ILogger<GreenPointsController> logger)
    {
        _greenPointsService = greenPointsService;
        _logger = logger;
    }

    /// <summary>
    /// 🌱 Green Points - Получить эко-статистику пользователя
    /// ИННОВАЦИЯ для российского рынка 2025!
    /// Экологические баллы за эко-френдли покупки 💜
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(GreenPointsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<GreenPointsDto>> GetGreenPoints(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Invalid or missing user ID in token");
            return Unauthorized(new { message = "Недействительный токен авторизации" });
        }

        try
        {
            var greenPoints = await _greenPointsService.GetGreenPoints(userId, cancellationToken);

            _logger.LogInformation("Retrieved green points for user {UserId}: {Points} points, {CO2} kg CO2 saved",
                userId, greenPoints.TotalGreenPoints, greenPoints.CO2Saved);

            return Ok(greenPoints);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving green points for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении эко-баллов" });
        }
    }

    /// <summary>
    /// Рассчитать эко-бонус для конкретной транзакции
    /// </summary>
    [HttpGet("bonus/{transactionId}")]
    [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
    public async Task<ActionResult<decimal>> CalculateGreenBonus(Guid transactionId, CancellationToken cancellationToken)
    {
        try
        {
            var bonus = await _greenPointsService.CalculateGreenBonus(transactionId, cancellationToken);

            _logger.LogInformation("Calculated green bonus for transaction {TransactionId}: {Bonus} points",
                transactionId, bonus);

            return Ok(new { transactionId, bonus });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating green bonus for transaction {TransactionId}", transactionId);
            return StatusCode(500, new { message = "Ошибка при расчете эко-бонуса" });
        }
    }

    /// <summary>
    /// Получить достижения пользователя
    /// </summary>
    [HttpGet("achievements")]
    [ProducesResponseType(typeof(List<EcoAchievementDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EcoAchievementDto>>> GetAchievements(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Недействительный токен авторизации" });
        }

        try
        {
            var greenPoints = await _greenPointsService.GetGreenPoints(userId, cancellationToken);

            _logger.LogInformation("Retrieved {Count} achievements for user {UserId}",
                greenPoints.Achievements.Count, userId);

            return Ok(greenPoints.Achievements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving achievements for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении достижений" });
        }
    }
}
