using LoyaltyCards.Application.DTOs.Wallet;
using LoyaltyCards.Application.Interfaces;

namespace LoyaltyCards.Infrastructure.Services;

/// <summary>
/// AI Smart Rewards - Умный помощник для рекомендаций
/// ИННОВАЦИЯ для российского рынка 2025!
/// </summary>
public class AIRecommendationService : IAIRecommendationService
{
    private readonly IUnitOfWork _unitOfWork;

    public AIRecommendationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<AIRecommendationDto>> GetSmartRecommendations(Guid userId, CancellationToken cancellationToken = default)
    {
        var recommendations = new List<AIRecommendationDto>();

        var cards = await _unitOfWork.LoyaltyCards.FindAsync(c => c.UserId == userId, cancellationToken);
        var transactions = await _unitOfWork.Transactions.FindAsync(t => t.UserId == userId, cancellationToken);

        // 1. Рекомендация: баллы скоро истекут
        foreach (var card in cards)
        {
            var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
            if (program?.PointsExpirationDays != null)
            {
                var expiringTransactions = transactions
                    .Where(t => t.LoyaltyCardId == card.Id &&
                                t.ExpiresAt.HasValue &&
                                t.ExpiresAt.Value <= DateTime.UtcNow.AddDays(7))
                    .Sum(t => t.Points);

                if (expiringTransactions > 0)
                {
                    var business = await _unitOfWork.Businesses.GetByIdAsync(program.BusinessId, cancellationToken);
                    recommendations.Add(new AIRecommendationDto
                    {
                        Title = "⚠️ Баллы скоро сгорят!",
                        Description = $"У вас есть {expiringTransactions:N0} баллов в {business?.Name}, которые истекают через 7 дней",
                        ActionText = "Потратить сейчас",
                        Type = "expiring",
                        Points = expiringTransactions,
                        BusinessId = business?.Id
                    });
                }
            }
        }

        // 2. Рекомендация: достаточно баллов для покупки
        foreach (var card in cards.Where(c => c.CurrentPoints >= 100))
        {
            var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
            var business = await _unitOfWork.Businesses.GetByIdAsync(program!.BusinessId, cancellationToken);

            var possibleDiscount = card.CurrentPoints * program.RublesPerPoint;

            recommendations.Add(new AIRecommendationDto
            {
                Title = "💰 Готово к использованию!",
                Description = $"В {business?.Name} вы можете получить скидку до {possibleDiscount:N0}₽",
                ActionText = "Использовать баллы",
                Type = "spend",
                Points = card.CurrentPoints,
                BusinessId = business?.Id
            });
        }

        // 3. Рекомендация: персонализированный челлендж
        var userTransactionCount = transactions.Count();
        if (userTransactionCount >= 5)
        {
            var avgPurchaseAmount = transactions.Average(t => t.Amount);
            recommendations.Add(new AIRecommendationDto
            {
                Title = "🎯 Челлендж для вас!",
                Description = $"Совершите 3 покупки на сумму от {avgPurchaseAmount * 1.2m:N0}₽ и получите бонус 500 баллов!",
                ActionText = "Принять челлендж",
                Type = "challenge",
                Points = 500
            });
        }

        // 4. Рекомендация: новые места для посещения
        var businesses = await _unitOfWork.Businesses.FindAsync(b => b.IsActive, cancellationToken);
        var userBusinessIds = cards.Select(c => c.LoyaltyProgram.BusinessId).Distinct();
        var newBusinesses = businesses.Where(b => !userBusinessIds.Contains(b.Id)).Take(2);

        foreach (var business in newBusinesses)
        {
            recommendations.Add(new AIRecommendationDto
            {
                Title = "✨ Новое место!",
                Description = $"Попробуйте {business.Name} - получите приветственный бонус!",
                ActionText = "Получить карту",
                Type = "earn",
                BusinessId = business.Id
            });
        }

        // 5. ИННОВАЦИЯ: Умный паттерн покупок
        var lastWeekTransactions = transactions
            .Where(t => t.CreatedAt >= DateTime.UtcNow.AddDays(-7))
            .ToList();

        if (lastWeekTransactions.Any())
        {
            var mostVisitedCard = lastWeekTransactions
                .GroupBy(t => t.LoyaltyCardId)
                .OrderByDescending(g => g.Count())
                .First();

            var card = cards.FirstOrDefault(c => c.Id == mostVisitedCard.Key);
            if (card != null)
            {
                var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
                var business = await _unitOfWork.Businesses.GetByIdAsync(program!.BusinessId, cancellationToken);

                recommendations.Add(new AIRecommendationDto
                {
                    Title = "🤖 AI заметил паттерн",
                    Description = $"Вы часто посещаете {business?.Name}! Еще {3 - lastWeekTransactions.Count} покупки до повышения уровня",
                    ActionText = "Узнать больше",
                    Type = "earn",
                    BusinessId = business?.Id
                });
            }
        }

        return recommendations.OrderByDescending(r => GetPriority(r.Type)).ToList();
    }

    private static int GetPriority(string type)
    {
        return type switch
        {
            "expiring" => 5, // Самый высокий приоритет
            "challenge" => 4,
            "spend" => 3,
            "earn" => 2,
            _ => 1
        };
    }
}
