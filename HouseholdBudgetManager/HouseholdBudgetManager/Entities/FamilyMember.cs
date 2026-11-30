using HouseholdBudgetManager.Entities.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HouseholdBudgetManager.Entities;

public class FamilyMember
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MaxLength(100)]
    [DisplayName("Фамилия")]
    public string Surname { get; private set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [DisplayName("Имя")]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(100)]
    [DisplayName("Отчество")]
    public string LastName { get; private set;  } = string.Empty;

    [Column(TypeName = "date")]
    [DisplayName("Дата рождения")]
    public DateTime BirthDate { get; private set; }

    [Browsable(false)]
    public FamilyRole Role { get; private set; }

    [NotMapped]
    [DisplayName("Роль")]
    public string RoleName => Role.GetDescription();

    public static FamilyMember CreateMember(int id, string name, string surname, string lastname, DateTime birthdate, FamilyRole role)
    {
        return new FamilyMember
        {
            Id = id,
            Surname = surname ?? string.Empty,
            Name = name ?? string.Empty,
            LastName = lastname ?? string.Empty,
            BirthDate = birthdate,
            Role = role
        };
    }

}
