using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReferralController : ControllerBase
{
    private readonly IReferralService _referralService;
    private readonly ILogger<ReferralController> _logger;

    public ReferralController(IReferralService referralService, ILogger<ReferralController> logger)
    {
        _referralService = referralService;
        _logger = logger;
    }

    /// <summary>
    /// 🎁 Получить или создать свой реферальный код
    /// КОНКУРЕНТНОЕ ПРЕИМУЩЕСТВО: Программа "Приведи друга"
    /// </summary>
    [HttpGet("my-code")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetMyReferralCode(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Недействительный токен" });
        }

        try
        {
            var code = await _referralService.GetUserReferralCode(userId, cancellationToken);

            if (code == null)
            {
                code = await _referralService.CreateReferralCode(userId, cancellationToken);
                _logger.LogInformation("Created new referral code {Code} for user {UserId}", code.Code, userId);
            }

            return Ok(new
            {
                code = code.Code,
                timesUsed = code.TimesUsed,
                maxUses = code.MaxUses,
                bonusForReferrer = code.BonusPointsForReferrer,
                bonusForReferred = code.BonusPointsForReferred,
                expiresAt = code.ExpiresAt,
                isActive = code.IsActive,
                shareUrl = $"{Request.Scheme}://{Request.Host}/register?ref={code.Code}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting referral code for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении реферального кода" });
        }
    }

    /// <summary>
    /// 📊 Получить статистику по рефералам
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetStatistics(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Недействительный токен" });
        }

        try
        {
            var stats = await _referralService.GetReferralStatistics(userId, cancellationToken);

            _logger.LogInformation("Retrieved referral statistics for user {UserId}", userId);

            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting referral statistics for user {UserId}", userId);
            return StatusCode(500, new { message = "Ошибка при получении статистики" });
        }
    }

    /// <summary>
    /// ✨ Применить реферальный код (используется при регистрации)
    /// </summary>
    [HttpPost("apply")]
    [AllowAnonymous] // Используется при регистрации
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> ApplyReferralCode(
        [FromBody] ApplyReferralRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest(new { message = "Код не может быть пустым" });
        }

        if (request.UserId == Guid.Empty)
        {
            return BadRequest(new { message = "Неверный ID пользователя" });
        }

        try
        {
            var result = await _referralService.UseReferralCode(request.Code, request.UserId, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            _logger.LogInformation("User {UserId} successfully used referral code {Code}", request.UserId, request.Code);

            return Ok(new
            {
                success = true,
                message = result.Message,
                bonusPoints = result.BonusPoints,
                referrerName = result.ReferrerName
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying referral code {Code} for user {UserId}", request.Code, request.UserId);
            return StatusCode(500, new { message = "Ошибка при применении реферального кода" });
        }
    }
}

public class ApplyReferralRequest
{
    public string Code { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}
