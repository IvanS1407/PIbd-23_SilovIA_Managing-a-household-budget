using HouseholdBudgetManager.Reports;
using Unity;

namespace HouseholdBudgetManager.Forms;

public partial class FormDirectoryReport : Form
{
    private readonly IUnityContainer _container;
    public FormDirectoryReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void buttonBuild_Click(object sender, EventArgs e)
    {
        try
        {
            if (!checkBoxMembers.Checked && !checkBoxBudgetCategories.Checked)
            {
                throw new Exception("Не выбран ни один справочник.");
            }

            var sfd = new SaveFileDialog()
            {
                Filter = "Docx Files | *.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                throw new Exception("Не выбран файл для отчета.");
            }

            if (_container.Resolve<DocReport>().CreateDoc(sfd.FileName, checkBoxMembers.Checked, checkBoxBudgetCategories.Checked))
            {
                MessageBox.Show("Документ сформирован", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Возникли ошибки при создании отчета. Подробности в логах", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при создании документа.", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
