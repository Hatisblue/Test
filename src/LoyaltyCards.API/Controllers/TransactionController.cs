using LoyaltyCards.Application.DTOs.Transaction;
using LoyaltyCards.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoyaltyCards.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly ILogger<TransactionController> _logger;

    public TransactionController(ITransactionService transactionService, ILogger<TransactionController> logger)
    {
        _transactionService = transactionService;
        _logger = logger;
    }

    /// <summary>
    /// Создать транзакцию (начисление/списание баллов)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TransactionDto>> CreateTransaction([FromBody] CreateTransactionRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var transaction = await _transactionService.CreateTransactionAsync(request, userId);
            return Ok(transaction);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании транзакции");
            return StatusCode(500, new { message = "Произошла ошибка при создании транзакции" });
        }
    }

    /// <summary>
    /// Получить историю транзакций пользователя
    /// </summary>
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetMyTransactions()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var transactions = await _transactionService.GetUserTransactionsAsync(userId);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении транзакций");
            return StatusCode(500, new { message = "Произошла ошибка при получении транзакций" });
        }
    }

    /// <summary>
    /// Получить историю транзакций карты
    /// </summary>
    [HttpGet("card/{cardId}")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetCardTransactions(Guid cardId)
    {
        try
        {
            var transactions = await _transactionService.GetCardTransactionsAsync(cardId);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении транзакций карты");
            return StatusCode(500, new { message = "Произошла ошибка при получении транзакций" });
        }
    }
}
