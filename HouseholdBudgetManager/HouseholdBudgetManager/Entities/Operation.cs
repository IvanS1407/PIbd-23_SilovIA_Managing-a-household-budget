using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HouseholdBudgetManager.Entities;

public class Operation
{
    [Key]
    public int Id { get; private set; }

    [Browsable(false)]
    public int FamilyMemberId { get; private set; }

    [NotMapped]
    [DisplayName("Член семьи")]
    public string FamilyMemberName => FamilyMember is null ? string.Empty : $"{FamilyMember.Surname} {FamilyMember.Name}";

    [NotMapped]
    [DisplayName("Статья")]
    public string CategoryName => Category?.Name ?? string.Empty;

    [Browsable(false)]
    public int CategoryId { get; private set; }

    [Precision(12, 2)]
    [DisplayName("Сумма")]
    public decimal Amount { get; private set; }

    [Column(TypeName = "timestamp")]
    [DisplayName("Дата")]
    public DateTime OperationDate { get; private set; }

    [DisplayName("Комментарий")]
    public string Comment { get; private set; } = string.Empty;

    [Browsable(false)]
    public FamilyMember? FamilyMember { get; private set; }

    [Browsable(false)]
    public BudgetCategory? Category { get; private set;  }

    public static Operation CreateOperation(int id, int familyMemberId, int categoryId, decimal amount,DateTime dateOperation, string comment)
    {
        return new Operation
        {
            Id = id,
            FamilyMemberId = familyMemberId,
            CategoryId = categoryId,
            Amount = amount,
            OperationDate = dateOperation,
            Comment = comment ?? string.Empty
        };
    }
}
