using HouseholdBudgetManager.Entities.Enums;
using HouseholdBudgetManager.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace HouseholdBudgetManager.Reports;

public class ChartReport
{
    private readonly IOperationRepository _operationRepository;
    private readonly ILogger<ChartReport> _logger;

    public ChartReport(IOperationRepository operationRepository, ILogger<ChartReport> logger)
    {
        _operationRepository = operationRepository ?? throw new ArgumentNullException(nameof(operationRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime dateTime)
    {
        _logger.LogInformation("Формирование документа с диаграммой расходов");
        _logger.LogDebug("Параметры: файл {filePath}, дата {date:dd.MM.yyyy}", filePath, dateTime);
        try
        {
            var data = GetExpenseByCategory(dateTime);
            var builder = new PdfBuilder(filePath).AddHeader("Отчет по семейному бюджету.");
            if (data.Count == 0)
            {
                builder.AddParagraph($"Расходов за {dateTime:dd.MM.yyyy} нет");
            }
            else
            {
                builder.AddPieChart($"Расходы за {dateTime:dd.MM.yyyy}", data);
            }

            builder.Build();
            _logger.LogInformation("Документ с диаграммой сформирован: {filePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа.");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetExpenseByCategory(DateTime dateTime)
    {
        var dateFrom = dateTime.Date;
        var dateTo = dateFrom.AddDays(1).AddTicks(-1);
        return _operationRepository
               .ReadOperations(dateFrom, dateTo)
               .Where(x => x.Category?.CategoryType == Entities.Enums.CategoryType.Expense)
               .GroupBy(x => x.CategoryName, (key, group) => new
               {
                   Name = key,
                   Sum = group.Sum(x => x.Amount)
               })
               .Select(x => (x.Name, (double)x.Sum))
               .ToList();
    }
}
