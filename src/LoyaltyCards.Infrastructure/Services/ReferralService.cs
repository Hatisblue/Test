using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyCards.Infrastructure.Services;

/// <summary>
/// Сервис реферальной программы "Приведи друга"
/// КОНКУРЕНТНОЕ ПРЕИМУЩЕСТВО для российского рынка 2025!
/// </summary>
public class ReferralService : IReferralService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReferralService> _logger;

    public ReferralService(ApplicationDbContext context, ILogger<ReferralService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ReferralCode> CreateReferralCode(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException("Пользователь не найден");
        }

        // Проверяем, нет ли уже активного кода
        var existingCode = await _context.ReferralCodes
            .Where(r => r.UserId == userId && r.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingCode != null)
        {
            return existingCode;
        }

        // Генерируем уникальный код
        var code = await GenerateUniqueCode(user.FirstName, user.LastName, cancellationToken);

        var referralCode = new ReferralCode
        {
            UserId = userId,
            Code = code,
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddYears(1), // Код действителен год
            BonusPointsForReferrer = 500, // Бонус пригласившему
            BonusPointsForReferred = 300  // Бонус новому пользователю
        };

        _context.ReferralCodes.Add(referralCode);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created referral code {Code} for user {UserId}", code, userId);

        return referralCode;
    }

    public async Task<ReferralUsageResult> UseReferralCode(string code, Guid newUserId, CancellationToken cancellationToken = default)
    {
        var referralCode = await _context.ReferralCodes
            .Include(r => r.User)
            .Where(r => r.Code == code.ToUpper() && r.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        if (referralCode == null)
        {
            return new ReferralUsageResult
            {
                Success = false,
                Message = "Неверный или неактивный реферальный код"
            };
        }

        // Проверяем срок действия
        if (referralCode.ExpiresAt.HasValue && referralCode.ExpiresAt.Value < DateTime.UtcNow)
        {
            return new ReferralUsageResult
            {
                Success = false,
                Message = "Срок действия реферального кода истек"
            };
        }

        // Проверяем лимит использований
        if (referralCode.TimesUsed >= referralCode.MaxUses)
        {
            return new ReferralUsageResult
            {
                Success = false,
                Message = "Реферальный код использован максимальное количество раз"
            };
        }

        // Проверяем, не пытается ли пользователь использовать свой собственный код
        if (referralCode.UserId == newUserId)
        {
            return new ReferralUsageResult
            {
                Success = false,
                Message = "Нельзя использовать собственный реферальный код"
            };
        }

        // Проверяем, не использовал ли пользователь уже этот код
        var alreadyUsed = await _context.Set<ReferralUsage>()
            .AnyAsync(ru => ru.ReferralCodeId == referralCode.Id && ru.ReferredUserId == newUserId, cancellationToken);

        if (alreadyUsed)
        {
            return new ReferralUsageResult
            {
                Success = false,
                Message = "Вы уже использовали этот реферальный код"
            };
        }

        // Создаем запись об использовании
        var usage = new ReferralUsage
        {
            ReferralCodeId = referralCode.Id,
            ReferredUserId = newUserId,
            BonusAwarded = referralCode.BonusPointsForReferred,
            BonusClaimed = false
        };

        _context.Set<ReferralUsage>().Add(usage);

        // Обновляем статистику реферального кода
        referralCode.TimesUsed++;
        referralCode.TotalReferrals++;

        // Начисляем бонусы пригласившему (на все его карты)
        var referrerCards = await _context.LoyaltyCards
            .Where(lc => lc.UserId == referralCode.UserId && !lc.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var card in referrerCards)
        {
            card.CurrentPoints += referralCode.BonusPointsForReferrer;
            card.TotalEarnedPoints += referralCode.BonusPointsForReferrer;

            // Создаем транзакцию
            var transaction = new Domain.Entities.Transaction
            {
                LoyaltyCardId = card.Id,
                Type = TransactionType.Earn,
                Points = referralCode.BonusPointsForReferrer,
                Amount = 0,
                Description = $"Бонус за приглашение друга (код: {code})",
                Metadata = new Dictionary<string, string>
                {
                    { "referralCode", code },
                    { "referredUserId", newUserId.ToString() }
                }
            };

            _context.Transactions.Add(transaction);
        }

        referralCode.TotalBonusEarned += referralCode.BonusPointsForReferrer * referrerCards.Count;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Referral code {Code} used by user {NewUserId}. Referrer {ReferrerId} received {Bonus} points",
            code, newUserId, referralCode.UserId, referralCode.BonusPointsForReferrer);

        return new ReferralUsageResult
        {
            Success = true,
            Message = $"Реферальный код применен! Вы получите {referralCode.BonusPointsForReferred} бонусных баллов",
            BonusPoints = referralCode.BonusPointsForReferred,
            ReferrerName = $"{referralCode.User.FirstName} {referralCode.User.LastName}"
        };
    }

    public async Task<ReferralCode?> GetUserReferralCode(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.ReferralCodes
            .Include(r => r.Usages)
            .Where(r => r.UserId == userId && r.IsActive)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ReferralStatistics> GetReferralStatistics(Guid userId, CancellationToken cancellationToken = default)
    {
        var referralCode = await _context.ReferralCodes
            .Include(r => r.Usages)
                .ThenInclude(u => u.ReferredUser)
            .Where(r => r.UserId == userId && r.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        if (referralCode == null)
        {
            return new ReferralStatistics
            {
                HasReferralCode = false
            };
        }

        var last30Days = DateTime.UtcNow.AddDays(-30);
        var recentReferrals = referralCode.Usages
            .Where(u => u.CreatedAt >= last30Days)
            .Count();

        return new ReferralStatistics
        {
            HasReferralCode = true,
            Code = referralCode.Code,
            TotalReferrals = referralCode.TotalReferrals,
            RecentReferrals = recentReferrals,
            TotalBonusEarned = referralCode.TotalBonusEarned,
            BonusPerReferral = referralCode.BonusPointsForReferrer,
            UsageLimit = referralCode.MaxUses,
            TimesUsed = referralCode.TimesUsed,
            ExpiresAt = referralCode.ExpiresAt,
            TopReferrals = referralCode.Usages
                .OrderByDescending(u => u.CreatedAt)
                .Take(5)
                .Select(u => new ReferralInfo
                {
                    UserName = $"{u.ReferredUser.FirstName} {u.ReferredUser.LastName}",
                    JoinedAt = u.CreatedAt,
                    BonusAwarded = u.BonusAwarded
                })
                .ToList()
        };
    }

    private async Task<string> GenerateUniqueCode(string firstName, string lastName, CancellationToken cancellationToken)
    {
        // Генерируем код на основе имени + случайные цифры
        var baseName = (firstName + lastName)
            .Replace(" ", "")
            .ToUpper()
            .Substring(0, Math.Min(firstName.Length + lastName.Length, 6));

        var random = new Random();
        string code;
        bool isUnique;

        do
        {
            var suffix = random.Next(100, 9999);
            code = $"{baseName}{suffix}";

            isUnique = !await _context.ReferralCodes
                .AnyAsync(r => r.Code == code, cancellationToken);
        }
        while (!isUnique);

        return code;
    }
}

public class ReferralUsageResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal BonusPoints { get; set; }
    public string? ReferrerName { get; set; }
}

public class ReferralStatistics
{
    public bool HasReferralCode { get; set; }
    public string Code { get; set; } = string.Empty;
    public int TotalReferrals { get; set; }
    public int RecentReferrals { get; set; }
    public decimal TotalBonusEarned { get; set; }
    public decimal BonusPerReferral { get; set; }
    public int UsageLimit { get; set; }
    public int TimesUsed { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public List<ReferralInfo> TopReferrals { get; set; } = new();
}

public class ReferralInfo
{
    public string UserName { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
    public decimal BonusAwarded { get; set; }
}
