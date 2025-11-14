using LoyaltyCards.Application.DTOs.Wallet;
using LoyaltyCards.Application.Interfaces;
using System.Text;
using System.Text.Json;

namespace LoyaltyCards.Infrastructure.Services;

public class WalletService : IWalletService
{
    private readonly IUnitOfWork _unitOfWork;

    public WalletService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<WalletPassDto> GenerateAppleWalletPass(Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _unitOfWork.LoyaltyCards.GetByIdAsync(cardId, cancellationToken);
        if (card == null)
        {
            throw new InvalidOperationException("Карта не найдена");
        }

        var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
        var business = program != null ? await _unitOfWork.Businesses.GetByIdAsync(program.BusinessId, cancellationToken) : null;

        // Генерация Apple Wallet Pass (pkpass format)
        var passJson = new
        {
            formatVersion = 1,
            passTypeIdentifier = "pass.com.loyaltycards",
            serialNumber = card.CardNumber,
            teamIdentifier = "YOUR_TEAM_ID",
            organizationName = business?.Name ?? "Loyalty Cards",
            description = $"Карта лояльности {business?.Name}",
            logoText = business?.Name,
            foregroundColor = "rgb(255, 255, 255)",
            backgroundColor = "rgb(14, 165, 233)",
            storeCard = new
            {
                headerFields = new[]
                {
                    new
                    {
                        key = "tier",
                        label = "УРОВЕНЬ",
                        value = card.CurrentTier
                    }
                },
                primaryFields = new[]
                {
                    new
                    {
                        key = "balance",
                        label = "БАЛАНС",
                        value = $"{card.CurrentPoints:N0} баллов"
                    }
                },
                secondaryFields = new[]
                {
                    new
                    {
                        key = "name",
                        label = "ВЛАДЕЛЕЦ",
                        value = "Держатель карты"
                    }
                },
                auxiliaryFields = new[]
                {
                    new
                    {
                        key = "expires",
                        label = "ДЕЙСТВУЕТ ДО",
                        value = card.ExpiresAt?.ToString("MM/yy") ?? "Бессрочно"
                    }
                },
                backFields = new[]
                {
                    new
                    {
                        key = "cardNumber",
                        label = "Номер карты",
                        value = card.CardNumber
                    },
                    new
                    {
                        key = "terms",
                        label = "Условия",
                        value = "Карта действительна во всех точках партнера. Баллы начисляются автоматически при покупке."
                    }
                }
            },
            barcode = new
            {
                message = card.QRCode,
                format = "PKBarcodeFormatQR",
                messageEncoding = "iso-8859-1"
            }
        };

        var passJsonString = JsonSerializer.Serialize(passJson);

        return new WalletPassDto
        {
            PassUrl = $"https://api.loyaltycards.ru/wallet/apple/{card.Id}",
            PassType = "apple",
            PassData = Encoding.UTF8.GetBytes(passJsonString)
        };
    }

    public async Task<WalletPassDto> GenerateGoogleWalletPass(Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _unitOfWork.LoyaltyCards.GetByIdAsync(cardId, cancellationToken);
        if (card == null)
        {
            throw new InvalidOperationException("Карта не найдена");
        }

        var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(card.LoyaltyProgramId, cancellationToken);
        var business = program != null ? await _unitOfWork.Businesses.GetByIdAsync(program.BusinessId, cancellationToken) : null;

        // Генерация Google Wallet Pass (JWT format)
        var passObject = new
        {
            id = $"loyaltycards.{card.Id}",
            classId = "loyaltycards.generic",
            loyaltyPoints = new
            {
                balance = new
                {
                    @string = $"{card.CurrentPoints:N0}"
                },
                label = "Баллов"
            },
            cardTitle = new
            {
                defaultValue = new
                {
                    language = "ru",
                    value = business?.Name ?? "Loyalty Cards"
                }
            },
            header = new
            {
                defaultValue = new
                {
                    language = "ru",
                    value = card.CurrentTier
                }
            },
            barcode = new
            {
                type = "QR_CODE",
                value = card.QRCode
            },
            hexBackgroundColor = "#0ea5e9",
            heroImage = new
            {
                sourceUri = new
                {
                    uri = business?.CoverImageUrl ?? "https://loyaltycards.ru/default-hero.png"
                }
            }
        };

        var passJsonString = JsonSerializer.Serialize(passObject);

        return new WalletPassDto
        {
            PassUrl = $"https://pay.google.com/gp/v/save/{Convert.ToBase64String(Encoding.UTF8.GetBytes(passJsonString))}",
            PassType = "google",
            PassData = Encoding.UTF8.GetBytes(passJsonString)
        };
    }
}
