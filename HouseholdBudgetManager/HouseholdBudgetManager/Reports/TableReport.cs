using HouseholdBudgetManager.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace HouseholdBudgetManager.Reports;

public class TableReport
{
    private readonly IOperationRepository _operationRepository;
    private readonly IBudgetPlanRepository _budgetPlanRepository;
    private readonly IBudgetCategoryRepository _budgetCategoryRepository;
    private readonly ILogger<TableReport> _logger;

    private static readonly string[] _headers = ["Член семьи / план", "Дата", "Факт", "План"];

    public TableReport(IOperationRepository operationRepository, IBudgetPlanRepository budgetPlanRepository, IBudgetCategoryRepository budgetCategoryRepository, ILogger<TableReport> logger)
    {
        _operationRepository = operationRepository ?? throw new ArgumentNullException(nameof(operationRepository));
        _budgetPlanRepository = budgetPlanRepository ?? throw new ArgumentNullException(nameof(budgetPlanRepository));
        _budgetCategoryRepository = budgetCategoryRepository ?? throw new ArgumentNullException(nameof(budgetCategoryRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int categoryId, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("Формирование отчета в Excel.");
        _logger.LogDebug("Параметры: файл {filePath}, статья {categoryId}, период {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}", filePath, categoryId, startDate, endDate);

        try
        {
            var category = _budgetCategoryRepository.ReadBudgetCategoryById(categoryId);
            new ExcelBuilder(filePath)
                    .AddHeader("Движение по статье бюджета", 0, 4)
                    .AddParagraph($"Статья: {category.Name}", 0)
                    .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                    .AddTable([14, 9, 11, 11], GetData(categoryId, startDate, endDate))
                    .Build();
            _logger.LogInformation("Табличный документ сформирован: {filePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Ошибка при формировании Excel-документа");
            return false;
        }
    }

    private List<string[]> GetData(int categoryId, DateTime startDate, DateTime endDate)
    {
        var operations = _operationRepository
                                    .ReadOperations(dateFrom: startDate, dateTo: endDate, categoryId: categoryId)
                                    .Select(x => new
                                    {
                                        Source = x.FamilyMemberName,
                                        Date = x.OperationDate,
                                        Fact = (decimal?)x.Amount,
                                        Plan = (decimal?)null
                                    });

        var plans = _budgetPlanRepository
                                .ReadBudgetPlans(dateFrom: startDate)
                                .Where(x => x.StartMonth <= endDate && x.BudgetPlanCategories.Any(y => y.CategoryId == categoryId))
                                .Select(x => new
                                {
                                    Source = $"План: {x.Name}",
                                    Date = x.StartMonth,
                                    Fact = (decimal?)null,
                                    Plan = (decimal?)x.BudgetPlanCategories
                                            .Where(y => y.CategoryId == categoryId)
                                            .Sum(y => y.PlannedAmount)
                                });

        var data = operations.Concat(plans).OrderBy(x => x.Date).ToList();

        return [
            _headers,
            .. data.Select(x => new string[]
            {
                x.Source,
                x.Date.ToString("dd:MM:yyyy"),
                x.Fact?.ToString("N2") ?? string.Empty,
                x.Plan?.ToString("N2") ?? string.Empty
            }),
            ["Итого", string.Empty, data.Sum(x => x.Fact ?? 0).ToString("N2"), data.Sum(x => x.Plan ?? 0).ToString("N2")]
        ];
    }
}
