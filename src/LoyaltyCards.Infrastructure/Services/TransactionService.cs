using LoyaltyCards.Application.DTOs.Transaction;
using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Domain.Enums;

namespace LoyaltyCards.Infrastructure.Services;

public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _unitOfWork;

    public TransactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionRequest request, Guid processedByUserId, CancellationToken cancellationToken = default)
    {
        var card = await _unitOfWork.LoyaltyCards.GetByIdAsync(request.LoyaltyCardId, cancellationToken);
        if (card == null)
        {
            throw new InvalidOperationException("Карта лояльности не найдена");
        }

        var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
        if (program == null)
        {
            throw new InvalidOperationException("Программа лояльности не найдена");
        }

        decimal points = 0;

        if (request.Type == TransactionType.Earn)
        {
            // Начисление баллов
            points = request.Amount * program.PointsPerRuble;

            if (program.MaxPointsPerTransaction.HasValue && points > program.MaxPointsPerTransaction.Value)
            {
                points = program.MaxPointsPerTransaction.Value;
            }

            card.CurrentPoints += points;
            card.TotalEarnedPoints += points;
        }
        else if (request.Type == TransactionType.Redeem)
        {
            // Списание баллов
            points = request.Amount / program.RublesPerPoint;

            if (card.CurrentPoints < points)
            {
                throw new InvalidOperationException("Недостаточно баллов");
            }

            if (program.MaxRedeemPerTransaction.HasValue && points > program.MaxRedeemPerTransaction.Value)
            {
                throw new InvalidOperationException($"Максимум {program.MaxRedeemPerTransaction.Value} баллов за транзакцию");
            }

            card.CurrentPoints -= points;
            card.TotalRedeemedPoints += points;
        }

        card.LastUsedAt = DateTime.UtcNow;

        var transaction = new Transaction
        {
            UserId = card.UserId,
            LoyaltyCardId = card.Id,
            LoyaltyProgramId = program.Id,
            Type = request.Type,
            Points = points,
            Amount = request.Amount,
            Description = request.Description ?? string.Empty,
            OrderId = request.OrderId,
            ProcessedByUserId = processedByUserId
        };

        await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
        await _unitOfWork.LoyaltyCards.UpdateAsync(card, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransactionDto
        {
            Id = transaction.Id,
            Type = transaction.Type,
            Points = transaction.Points,
            Amount = transaction.Amount,
            Description = transaction.Description,
            CreatedAt = transaction.CreatedAt
        };
    }

    public async Task<IEnumerable<TransactionDto>> GetUserTransactionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var transactions = await _unitOfWork.Transactions.FindAsync(t => t.UserId == userId, cancellationToken);
        return transactions.OrderByDescending(t => t.CreatedAt).Select(t => new TransactionDto
        {
            Id = t.Id,
            Type = t.Type,
            Points = t.Points,
            Amount = t.Amount,
            Description = t.Description,
            CreatedAt = t.CreatedAt
        });
    }

    public async Task<IEnumerable<TransactionDto>> GetCardTransactionsAsync(Guid cardId, CancellationToken cancellationToken = default)
    {
        var transactions = await _unitOfWork.Transactions.FindAsync(t => t.LoyaltyCardId == cardId, cancellationToken);
        return transactions.OrderByDescending(t => t.CreatedAt).Select(t => new TransactionDto
        {
            Id = t.Id,
            Type = t.Type,
            Points = t.Points,
            Amount = t.Amount,
            Description = t.Description,
            CreatedAt = t.CreatedAt
        });
    }
}
