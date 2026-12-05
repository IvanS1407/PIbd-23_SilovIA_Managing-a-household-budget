using HouseholdBudgetManager.Reports;
using Unity;

namespace HouseholdBudgetManager.Forms
{
    public partial class FormExpensesByCategoryReport : Form
    {
        private readonly IUnityContainer _container;
        private string _fileName = string.Empty;

        public FormExpensesByCategoryReport(IUnityContainer container)
        {
            InitializeComponent();

            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "PDF файлы | *.pdf"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _fileName = sfd.FileName;
                labelFileName.Text = Path.GetFileName(_fileName);
            }
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_fileName))
                {
                    throw new Exception("Отсутвует имя файла.");
                }

                if (_container.Resolve<ChartReport>().CreateChart(_fileName, dateTimePickerReportDate.Value))
                {
                    MessageBox.Show("Документ сформирован.", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при создании отчета. Подробности в логах", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
