using HouseholdBudgetManager.Reports;
using HouseholdBudgetManager.Repositories.Interfaces;
using Unity;

namespace HouseholdBudgetManager.Forms;

public partial class FormCategoriesFactPlanReport : Form
{
    private readonly IUnityContainer _container;
    public FormCategoriesFactPlanReport(IUnityContainer container, IBudgetCategoryRepository budgetCategoryRepository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));

        comboBoxBudgetCategory.DataSource = budgetCategoryRepository.ReadBudgetCategories();
        comboBoxBudgetCategory.DisplayMember = "Name";
        comboBoxBudgetCategory.ValueMember = "Id";
        comboBoxBudgetCategory.SelectedIndex = -1;

        dateTimePickerStart.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    }

    private void buttonSelectFilePath_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog()
        {
            Filter = "Таблицы Excel | *.xlsx"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }
        textBoxFilePath.Text = dialog.FileName;
    }

    private void buttonBuild_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                throw new Exception("Отсутсвует имя файла для отчета.");
            }
            if (comboBoxBudgetCategory.SelectedIndex < 0)
            {
                throw new Exception("Не выбрана статья бюджета.");
            }
            if (dateTimePickerEnd.Value.Date < dateTimePickerStart.Value.Date)
            {
                throw new Exception("Дата начала не может привышать дату окончания.");
            }

            if (_container.Resolve<TableReport>()
                    .CreateTable(textBoxFilePath.Text, (int)comboBoxBudgetCategory.SelectedValue!,
                                 dateTimePickerStart.Value.Date, dateTimePickerEnd.Value.Date))
            {
                MessageBox.Show("Документ сформирован", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Возникли ошибки при формировании документа. Подробности в логах.", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
