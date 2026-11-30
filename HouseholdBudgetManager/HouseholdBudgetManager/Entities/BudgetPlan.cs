using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HouseholdBudgetManager.Entities;

public class BudgetPlan
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MaxLength(100)]
    [DisplayName("План")]
    public string Name { get; private set; } = string.Empty;

    [Column(TypeName = "date")]
    [DisplayName("Начальный месяц")]
    public DateTime StartMonth { get; private set; }

    [DisplayName("Последующие месяцы")]
    public int MonthsCount { get; private set; }

    [Column(TypeName = "timestamp")]
    [DisplayName("Дата создания")]
    public DateTime CreatedDate { get; private set; }

    [Browsable(false)]
    public ICollection<BudgetPlanCategory> BudgetPlanCategories { get; private set; } = new List<BudgetPlanCategory>();

    [NotMapped]
    [DisplayName("Статьи плана")]
    public string CategoriesDescription => string.Join(", ", BudgetPlanCategories.Select(x => $"{x.Category?.Name} {x.PlannedAmount:N2}"));

    public static BudgetPlan CreateBudgetPlan(int id, string name, DateTime startMonth, int monthsCount, IEnumerable<BudgetPlanCategory> budgetPlanCategories)
    {
        return new BudgetPlan
        {
            Id = id,
            Name = name,
            StartMonth = startMonth,
            MonthsCount = monthsCount,
            CreatedDate = DateTime.Now,
            BudgetPlanCategories = budgetPlanCategories?.ToList() ?? new List<BudgetPlanCategory>()
        };
    }
}
