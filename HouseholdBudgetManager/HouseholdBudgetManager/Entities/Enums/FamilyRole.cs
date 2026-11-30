using System.ComponentModel;

namespace HouseholdBudgetManager.Entities.Enums;

public enum FamilyRole
{
    [Description("Не указана")]
    None = 0,
    [Description("Родитель")]
    Parent = 1,
    [Description("Ребенок")]
    Child = 2,
    [Description("Другое")]
    Other = 3
}
