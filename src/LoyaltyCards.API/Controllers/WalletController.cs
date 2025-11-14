using LoyaltyCards.Application.DTOs.Wallet;
using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyCards.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly ILogger<WalletController> _logger;

    public WalletController(IWalletService walletService, ILogger<WalletController> logger)
    {
        _walletService = walletService;
        _logger = logger;
    }

    /// <summary>
    /// Генерация Apple Wallet Pass для карты лояльности
    /// </summary>
    [HttpPost("apple/{cardId}")]
    [ProducesResponseType(typeof(WalletPassDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WalletPassDto>> AddToAppleWallet(Guid cardId, CancellationToken cancellationToken)
    {
        try
        {
            var pass = await _walletService.GenerateAppleWalletPass(cardId, cancellationToken);
            _logger.LogInformation("Generated Apple Wallet pass for card {CardId}", cardId);
            return Ok(pass);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Card {CardId} not found", cardId);
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Генерация Google Wallet Pass для карты лояльности (поддержка Huawei)
    /// </summary>
    [HttpPost("google/{cardId}")]
    [ProducesResponseType(typeof(WalletPassDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WalletPassDto>> AddToGoogleWallet(Guid cardId, CancellationToken cancellationToken)
    {
        try
        {
            var pass = await _walletService.GenerateGoogleWalletPass(cardId, cancellationToken);
            _logger.LogInformation("Generated Google Wallet pass for card {CardId}", cardId);
            return Ok(pass);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Card {CardId} not found", cardId);
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Универсальный endpoint для добавления в любой кошелек
    /// </summary>
    [HttpPost("add")]
    [ProducesResponseType(typeof(WalletPassDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WalletPassDto>> AddToWallet(
        [FromBody] AddToWalletRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            WalletPassDto pass = request.WalletType.ToLower() switch
            {
                "apple" => await _walletService.GenerateAppleWalletPass(request.LoyaltyCardId, cancellationToken),
                "google" => await _walletService.GenerateGoogleWalletPass(request.LoyaltyCardId, cancellationToken),
                "huawei" => await _walletService.GenerateGoogleWalletPass(request.LoyaltyCardId, cancellationToken), // Huawei использует Google Wallet формат
                _ => throw new ArgumentException($"Неподдерживаемый тип кошелька: {request.WalletType}")
            };

            _logger.LogInformation("Generated {WalletType} pass for card {CardId}",
                request.WalletType, request.LoyaltyCardId);

            return Ok(pass);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid wallet type: {WalletType}", request.WalletType);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Card {CardId} not found", request.LoyaltyCardId);
            return NotFound(new { message = ex.Message });
        }
    }
}
