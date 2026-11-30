using HouseholdBudgetManager.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HouseholdBudgetManager.Entities;

[Index(nameof(Name), IsUnique = true)]
public class BudgetCategory
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MaxLength(150)]
    [DisplayName("Название")]
    public string Name { get; private set; } = string.Empty;

    [NotMapped]
    [DisplayName("Тип")]
    public string CategoryTypeName => CategoryType.GetDescription();

    [NotMapped]
    [DisplayName("Способы оплаты")]
    public string PaymentMethodsName => PaymentMethods.GetDescription();

    [Browsable(false)]
    public CategoryType CategoryType { get; private set; }

    [Browsable(false)]
    public PaymentMethods PaymentMethods { get; private set; }

    public static BudgetCategory CreateCategory(int id, string name, CategoryType type, PaymentMethods paymentMethods)
    {
        return new BudgetCategory
        {
            Id = id,
            Name = name ?? string.Empty,
            CategoryType = type,
            PaymentMethods = paymentMethods
        };
    }
}
