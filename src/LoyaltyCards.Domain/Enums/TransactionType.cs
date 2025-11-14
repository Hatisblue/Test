namespace LoyaltyCards.Domain.Enums;

public enum TransactionType
{
    Earn = 0,             // Начисление баллов
    Redeem = 1,           // Списание баллов
    Expire = 2,           // Истечение срока
    Adjustment = 3,       // Корректировка
    Bonus = 4,            // Бонус
    Refund = 5            // Возврат
}
