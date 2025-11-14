using LoyaltyCards.Application.DTOs.LoyaltyCard;
using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyCards.Infrastructure.Services;

public class LoyaltyCardService : ILoyaltyCardService
{
    private readonly IUnitOfWork _unitOfWork;

    public LoyaltyCardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LoyaltyCardDto> CreateLoyaltyCardAsync(CreateLoyaltyCardRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(request.LoyaltyProgramId, cancellationToken);
        if (program == null)
        {
            throw new InvalidOperationException("Программа лояльности не найдена");
        }

        var cardNumber = GenerateCardNumber();
        var qrCode = GenerateQRCode(cardNumber);

        var card = new LoyaltyCard
        {
            UserId = userId,
            LoyaltyProgramId = request.LoyaltyProgramId,
            CardNumber = cardNumber,
            QRCode = qrCode,
            Barcode = cardNumber,
            CurrentPoints = program.WelcomeBonusPoints,
            TotalEarnedPoints = program.WelcomeBonusPoints,
            IsActive = true
        };

        await _unitOfWork.LoyaltyCards.AddAsync(card, cancellationToken);

        // Создаем транзакцию для приветственного бонуса если он есть
        if (program.WelcomeBonusPoints > 0)
        {
            var transaction = new Transaction
            {
                UserId = userId,
                LoyaltyCardId = card.Id,
                LoyaltyProgramId = program.Id,
                Type = TransactionType.Bonus,
                Points = program.WelcomeBonusPoints,
                Amount = 0,
                Description = "Приветственный бонус"
            };

            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCardDtoAsync(card.Id, cancellationToken);
    }

    public async Task<LoyaltyCardDto?> GetLoyaltyCardByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await GetCardDtoAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<LoyaltyCardDto>> GetUserLoyaltyCardsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cards = await _unitOfWork.LoyaltyCards.FindAsync(lc => lc.UserId == userId, cancellationToken);
        var result = new List<LoyaltyCardDto>();

        foreach (var card in cards)
        {
            var dto = await GetCardDtoAsync(card.Id, cancellationToken);
            if (dto != null)
            {
                result.Add(dto);
            }
        }

        return result;
    }

    private async Task<LoyaltyCardDto?> GetCardDtoAsync(Guid cardId, CancellationToken cancellationToken)
    {
        var card = await _unitOfWork.LoyaltyCards.GetByIdAsync(cardId, cancellationToken);
        if (card == null) return null;

        var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
        var business = program != null ? await _unitOfWork.Businesses.GetByIdAsync(program.BusinessId, cancellationToken) : null;

        return new LoyaltyCardDto
        {
            Id = card.Id,
            CardNumber = card.CardNumber,
            QRCode = card.QRCode,
            CurrentPoints = card.CurrentPoints,
            TotalEarnedPoints = card.TotalEarnedPoints,
            TotalRedeemedPoints = card.TotalRedeemedPoints,
            CurrentTier = card.CurrentTier,
            IsActive = card.IsActive,
            CreatedAt = card.CreatedAt,
            LastUsedAt = card.LastUsedAt,
            Business = business != null ? new BusinessInfo
            {
                Id = business.Id,
                Name = business.Name,
                LogoUrl = business.LogoUrl
            } : new BusinessInfo()
        };
    }

    private static string GenerateCardNumber()
    {
        var timestamp = DateTime.UtcNow.Ticks;
        var random = new Random().Next(1000, 9999);
        return $"LC{timestamp}{random}";
    }

    private static string GenerateQRCode(string cardNumber)
    {
        return $"https://loyaltycards.ru/scan/{cardNumber}";
    }
}
