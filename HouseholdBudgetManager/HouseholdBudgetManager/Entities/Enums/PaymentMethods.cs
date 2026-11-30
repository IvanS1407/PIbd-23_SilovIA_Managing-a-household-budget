using System.ComponentModel;

namespace HouseholdBudgetManager.Entities.Enums;

[Flags]
public enum PaymentMethods
{
    [Description("Не указан")]
    None = 0,
    [Description("Наличные")]
    Cash = 1,
    [Description("Банковская карта")]
    Card = 2,
    [Description("Перевод")]
    BankTransfer = 4,
    [Description("Онлайн-платеж")]
    Online = 8
}
