using LoyaltyCards.Application.DTOs.Transaction;

namespace LoyaltyCards.Application.Interfaces;

public interface ITransactionService
{
    Task<TransactionDto> CreateTransactionAsync(CreateTransactionRequest request, Guid processedByUserId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TransactionDto>> GetUserTransactionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TransactionDto>> GetCardTransactionsAsync(Guid cardId, CancellationToken cancellationToken = default);
}
