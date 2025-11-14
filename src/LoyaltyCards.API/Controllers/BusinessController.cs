using LoyaltyCards.Application.DTOs.Business;
using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusinessController : ControllerBase
{
    private readonly IBusinessService _businessService;
    private readonly ILogger<BusinessController> _logger;

    public BusinessController(IBusinessService businessService, ILogger<BusinessController> logger)
    {
        _businessService = businessService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<BusinessDto>> CreateBusiness([FromBody] CreateBusinessRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var business = await _businessService.CreateBusinessAsync(request, userId);
            return Ok(business);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании бизнеса");
            return StatusCode(500, new { message = "Произошла ошибка при создании бизнеса" });
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<BusinessDto>>> GetAllBusinesses()
    {
        try
        {
            var businesses = await _businessService.GetAllBusinessesAsync();
            return Ok(businesses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка бизнесов");
            return StatusCode(500, new { message = "Произошла ошибка при получении списка бизнесов" });
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<BusinessDto>> GetBusinessById(Guid id)
    {
        try
        {
            var business = await _businessService.GetBusinessByIdAsync(id);
            if (business == null)
                return NotFound();

            return Ok(business);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении бизнеса");
            return StatusCode(500, new { message = "Произошла ошибка при получении бизнеса" });
        }
    }

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<BusinessDto>>> GetMyBusinesses()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var businesses = await _businessService.GetUserBusinessesAsync(userId);
            return Ok(businesses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении бизнесов пользователя");
            return StatusCode(500, new { message = "Произошла ошибка при получении бизнесов" });
        }
    }
}
