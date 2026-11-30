using System.ComponentModel;
using System.Reflection;

namespace HouseholdBudgetManager.Entities.Enums;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var type = value.GetType();
        if (type.IsDefined(typeof(FlagsAttribute), false) && Convert.ToInt64(value) != 0)
        {
            return string.Join(", ", Enum.GetValues(type)
                                         .Cast<Enum>()
                                         .Where(x => Convert.ToInt64(x) != 0 && value.HasFlag(x))
                                         .Select(GetSingleDescription));
        }
        return GetSingleDescription(value);
    }

    private static string GetSingleDescription(Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        return field?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? value.ToString();
    }
}
