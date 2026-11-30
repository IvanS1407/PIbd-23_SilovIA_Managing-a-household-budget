using System.ComponentModel;

namespace HouseholdBudgetManager.Entities.Enums;

public enum CategoryType
{
    [Description("Не указано")]
    None = 0,
    [Description("Доход")]
    Income = 1,
    [Description("Расход")]
    Expense = 2
}
