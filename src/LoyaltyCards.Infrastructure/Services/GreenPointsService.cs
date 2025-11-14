using LoyaltyCards.Application.DTOs.Wallet;
using LoyaltyCards.Application.Interfaces;

namespace LoyaltyCards.Infrastructure.Services;

/// <summary>
/// Green Points - Экологические баллы
/// ИННОВАЦИЯ для российского рынка 2025!
/// Начисление дополнительных баллов за эко-френдли покупки
/// </summary>
public class GreenPointsService : IGreenPointsService
{
    private readonly IUnitOfWork _unitOfWork;

    public GreenPointsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GreenPointsDto> GetGreenPoints(Guid userId, CancellationToken cancellationToken = default)
    {
        var transactions = await _unitOfWork.Transactions.FindAsync(
            t => t.UserId == userId,
            cancellationToken);

        // Подсчет эко-покупок (транзакции с метаданными "eco-friendly")
        var ecoTransactions = transactions
            .Where(t => t.Metadata != null && t.Metadata.Contains("eco-friendly"))
            .ToList();

        var totalGreenPoints = ecoTransactions.Sum(t => t.Points * 0.5m); // 50% бонус к обычным баллам
        var co2Saved = ecoTransactions.Count * 2.5m; // Примерно 2.5 кг CO2 на покупку

        var level = GetEcoLevel(totalGreenPoints);
        var achievements = GetEcoAchievements(ecoTransactions.Count, co2Saved);

        return new GreenPointsDto
        {
            TotalGreenPoints = totalGreenPoints,
            CO2Saved = co2Saved,
            EcoFriendlyPurchases = ecoTransactions.Count,
            Level = level,
            Achievements = achievements
        };
    }

    public async Task<decimal> CalculateGreenBonus(Guid transactionId, CancellationToken cancellationToken = default)
    {
        var transaction = await _unitOfWork.Transactions.GetByIdAsync(transactionId, cancellationToken);
        if (transaction == null) return 0;

        // Проверка эко-френдли атрибутов
        var isEcoFriendly = transaction.Metadata?.Contains("eco-friendly") ?? false;
        var hasReusableBag = transaction.Metadata?.Contains("reusable-bag") ?? false;
        var isPublicTransport = transaction.Metadata?.Contains("public-transport") ?? false;

        decimal bonus = 0;

        if (isEcoFriendly) bonus += transaction.Points * 0.5m; // 50% бонус
        if (hasReusableBag) bonus += 10; // +10 баллов за свой пакет
        if (isPublicTransport) bonus += 20; // +20 баллов за общественный транспорт

        return bonus;
    }

    private static string GetEcoLevel(decimal greenPoints)
    {
        return greenPoints switch
        {
            >= 1000 => "🌳 Эко-Герой",
            >= 500 => "🌿 Эко-Чемпион",
            >= 100 => "♻️ Эко-Друг",
            >= 10 => "🌱 Эко-Новичок",
            _ => "🌍 Эко-Старт"
        };
    }

    private static List<EcoAchievementDto> GetEcoAchievements(int purchaseCount, decimal co2Saved)
    {
        var achievements = new List<EcoAchievementDto>
        {
            new()
            {
                Name = "Первый шаг",
                Description = "Совершите первую эко-покупку",
                Icon = "🌱",
                IsUnlocked = purchaseCount >= 1,
                UnlockedAt = purchaseCount >= 1 ? DateTime.UtcNow : null
            },
            new()
            {
                Name = "Эко-привычка",
                Description = "10 эко-френдли покупок",
                Icon = "♻️",
                IsUnlocked = purchaseCount >= 10,
                UnlockedAt = purchaseCount >= 10 ? DateTime.UtcNow : null
            },
            new()
            {
                Name = "Спаситель планеты",
                Description = "Сохранено 50+ кг CO2",
                Icon = "🌍",
                IsUnlocked = co2Saved >= 50,
                UnlockedAt = co2Saved >= 50 ? DateTime.UtcNow : null
            },
            new()
            {
                Name = "Эко-легенда",
                Description = "100 эко-френдли покупок",
                Icon = "🌳",
                IsUnlocked = purchaseCount >= 100,
                UnlockedAt = purchaseCount >= 100 ? DateTime.UtcNow : null
            },
            new()
            {
                Name = "Углеродная нейтральность",
                Description = "Сохранено 500+ кг CO2",
                Icon = "⭐",
                IsUnlocked = co2Saved >= 500,
                UnlockedAt = co2Saved >= 500 ? DateTime.UtcNow : null
            }
        };

        return achievements;
    }
}
