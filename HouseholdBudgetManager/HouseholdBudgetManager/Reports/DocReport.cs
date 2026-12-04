using HouseholdBudgetManager.Entities.Enums;
using HouseholdBudgetManager.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace HouseholdBudgetManager.Reports;

public class DocReport
{
    private readonly IFamilyMemberRepository _memberRepository;
    private readonly IBudgetCategoryRepository _budgetCategoryRepository;
    private readonly ILogger<DocReport> _logger;

    public DocReport(IFamilyMemberRepository memberRepository, IBudgetCategoryRepository budgetCategoryRepository, ILogger<DocReport> logger)
    {
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _budgetCategoryRepository = budgetCategoryRepository ?? throw new ArgumentNullException(nameof(budgetCategoryRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateDoc(string filePath, bool includeMembers, bool includeBudgetCategory)
    {
        try
        {
            var builder = new WordBuilder(filePath).AddHeader("Документ со справочниками");
            if (includeMembers)
            {
                builder.AddParagraph("Животные").AddTable([1900, 1700, 1900, 1800, 1700], GetFamilyMembers());
            }
            if (includeBudgetCategory)
            {
                builder.AddParagraph("Статьи бюджета").AddTable([3000, 2000, 4000], GetBudgetCategories());
            }

            builder.Build();
            _logger.LogInformation("Документ со справочниками сформирован: {filePath}.", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Ошибка при сформировании документа.");
            return false;
        }
    }

    private List<string[]> GetFamilyMembers()
    {
        return [
            ["Фамилия", "Имя", "Отчество", "Дата рождения", "Роль"],
            .. _memberRepository
               .ReadFamilyMembers()
               .Select(x => new string[] {x.Surname, x.Name, x.LastName, x.BirthDate.ToString(), x.Role.GetDescription()})
        ];
    }

    private List<string[]> GetBudgetCategories()
    {
        return [
            ["Название", "Тип", "Способы оплаты"],
            .. _budgetCategoryRepository
               .ReadBudgetCategories()
               .Select(x => new string[] {x.Name, x.CategoryType.GetDescription(), x.PaymentMethods.GetDescription()})
        ];
    }
}
