using LoyaltyCards.Application.DTOs.Wallet;
using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AIRecommendationsController : ControllerBase
{
    private readonly IAIRecommendationService _aiService;
    private readonly ILogger<AIRecommendationsController> _logger;

    public AIRecommendationsController(
        IAIRecommendationService aiService,
        ILogger<AIRecommendationsController> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    /// <summary>
    /// 🤖 AI Smart Rewards - Получить персонализированные рекомендации
    /// ИННОВАЦИЯ 2025: Умный помощник анализирует ваши покупки и дает советы
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AIRecommendationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIRecommendationDto>>> GetRecommendations(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Invalid or missing user ID in token");
            return Unauthorized(new { message = "Недействительный токен авторизации" });
        }

        try
        {
            var recommendations = await _aiService.GetSmartRecommendations(userId, cancellationToken);

            _logger.LogInformation("Generated {Count} AI recommendations for user {UserId}",
                recommendations.Count, userId);

            return Ok(recommendations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating recommendations for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при генерации рекомендаций" });
        }
    }

    /// <summary>
    /// Получить рекомендации по конкретному типу
    /// </summary>
    [HttpGet("{type}")]
    [ProducesResponseType(typeof(List<AIRecommendationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIRecommendationDto>>> GetRecommendationsByType(
        string type,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Недействительный токен авторизации" });
        }

        try
        {
            var allRecommendations = await _aiService.GetSmartRecommendations(userId, cancellationToken);
            var filtered = allRecommendations.Where(r => r.Type == type).ToList();

            _logger.LogInformation("Filtered {Count} recommendations of type {Type} for user {UserId}",
                filtered.Count, type, userId);

            return Ok(filtered);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error filtering recommendations for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении рекомендаций" });
        }
    }
}
