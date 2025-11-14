using LoyaltyCards.Application.DTOs.LoyaltyCard;
using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoyaltyCardController : ControllerBase
{
    private readonly ILoyaltyCardService _loyaltyCardService;
    private readonly ILogger<LoyaltyCardController> _logger;

    public LoyaltyCardController(ILoyaltyCardService loyaltyCardService, ILogger<LoyaltyCardController> logger)
    {
        _loyaltyCardService = loyaltyCardService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<LoyaltyCardDto>> CreateLoyaltyCard([FromBody] CreateLoyaltyCardRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var card = await _loyaltyCardService.CreateLoyaltyCardAsync(request, userId);
            return Ok(card);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании карты лояльности");
            return StatusCode(500, new { message = "Произошла ошибка при создании карты" });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoyaltyCardDto>>> GetMyCards()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var cards = await _loyaltyCardService.GetUserLoyaltyCardsAsync(userId);
            return Ok(cards);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении карт лояльности");
            return StatusCode(500, new { message = "Произошла ошибка при получении карт" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoyaltyCardDto>> GetCardById(Guid id)
    {
        try
        {
            var card = await _loyaltyCardService.GetLoyaltyCardByIdAsync(id);
            if (card == null)
                return NotFound();

            return Ok(card);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении карты лояльности");
            return StatusCode(500, new { message = "Произошла ошибка при получении карты" });
        }
    }
}
