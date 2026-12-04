namespace HouseholdBudgetManager.Forms
{
    partial class FormCategoriesFactPlanReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonBuild = new Button();
            dateTimePickerStart = new DateTimePicker();
            dateTimePickerEnd = new DateTimePicker();
            labelStartDate = new Label();
            labelEndDate = new Label();
            labelBudgetCategory = new Label();
            comboBoxBudgetCategory = new ComboBox();
            labelFilePath = new Label();
            textBoxFilePath = new TextBox();
            buttonSelectFilePath = new Button();
            SuspendLayout();
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(12, 247);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(127, 26);
            buttonBuild.TabIndex = 0;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Format = DateTimePickerFormat.Short;
            dateTimePickerStart.Location = new Point(155, 65);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(106, 26);
            dateTimePickerStart.TabIndex = 1;
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Format = DateTimePickerFormat.Short;
            dateTimePickerEnd.Location = new Point(155, 112);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(106, 26);
            dateTimePickerEnd.TabIndex = 2;
            // 
            // labelStartDate
            // 
            labelStartDate.AutoSize = true;
            labelStartDate.Location = new Point(12, 71);
            labelStartDate.Name = "labelStartDate";
            labelStartDate.Size = new Size(87, 19);
            labelStartDate.TabIndex = 3;
            labelStartDate.Text = "Дата начала";
            // 
            // labelEndDate
            // 
            labelEndDate.AutoSize = true;
            labelEndDate.Location = new Point(12, 118);
            labelEndDate.Name = "labelEndDate";
            labelEndDate.Size = new Size(112, 19);
            labelEndDate.TabIndex = 4;
            labelEndDate.Text = "Дата окончания";
            // 
            // labelBudgetCategory
            // 
            labelBudgetCategory.AutoSize = true;
            labelBudgetCategory.Location = new Point(12, 24);
            labelBudgetCategory.Name = "labelBudgetCategory";
            labelBudgetCategory.Size = new Size(112, 19);
            labelBudgetCategory.TabIndex = 5;
            labelBudgetCategory.Text = "Статья бюджета";
            // 
            // comboBoxBudgetCategory
            // 
            comboBoxBudgetCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBudgetCategory.FormattingEnabled = true;
            comboBoxBudgetCategory.Location = new Point(155, 21);
            comboBoxBudgetCategory.Name = "comboBoxBudgetCategory";
            comboBoxBudgetCategory.Size = new Size(229, 27);
            comboBoxBudgetCategory.TabIndex = 6;
            // 
            // labelFilePath
            // 
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(12, 166);
            labelFilePath.Name = "labelFilePath";
            labelFilePath.Size = new Size(102, 19);
            labelFilePath.TabIndex = 7;
            labelFilePath.Text = "Путь до файла";
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(155, 166);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.ReadOnly = true;
            textBoxFilePath.Size = new Size(379, 26);
            textBoxFilePath.TabIndex = 8;
            // 
            // buttonSelectFilePath
            // 
            buttonSelectFilePath.Location = new Point(540, 165);
            buttonSelectFilePath.Name = "buttonSelectFilePath";
            buttonSelectFilePath.Size = new Size(123, 26);
            buttonSelectFilePath.TabIndex = 9;
            buttonSelectFilePath.Text = "Выбрать файл";
            buttonSelectFilePath.UseVisualStyleBackColor = true;
            buttonSelectFilePath.Click += buttonSelectFilePath_Click;
            // 
            // FormExcelReport
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 285);
            Controls.Add(buttonSelectFilePath);
            Controls.Add(textBoxFilePath);
            Controls.Add(labelFilePath);
            Controls.Add(comboBoxBudgetCategory);
            Controls.Add(labelBudgetCategory);
            Controls.Add(labelEndDate);
            Controls.Add(labelStartDate);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(dateTimePickerStart);
            Controls.Add(buttonBuild);
            Name = "FormExcelReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по планам";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonBuild;
        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private Label labelStartDate;
        private Label labelEndDate;
        private Label labelBudgetCategory;
        private ComboBox comboBoxBudgetCategory;
        private Label labelFilePath;
        private TextBox textBoxFilePath;
        private Button buttonSelectFilePath;
    }
}