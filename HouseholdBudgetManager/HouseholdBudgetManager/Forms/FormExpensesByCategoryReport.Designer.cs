namespace HouseholdBudgetManager.Forms
{
    partial class FormExpensesByCategoryReport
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
            buttonSelectFile = new Button();
            buttonBuild = new Button();
            labelFileName = new Label();
            labelDate = new Label();
            dateTimePickerReportDate = new DateTimePicker();
            SuspendLayout();
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(12, 12);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(129, 26);
            buttonSelectFile.TabIndex = 0;
            buttonSelectFile.Text = "Выбрать файл";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(12, 135);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(121, 26);
            buttonBuild.TabIndex = 1;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // labelFileName
            // 
            labelFileName.AutoSize = true;
            labelFileName.Location = new Point(207, 16);
            labelFileName.Name = "labelFileName";
            labelFileName.Size = new Size(41, 19);
            labelFileName.TabIndex = 2;
            labelFileName.Text = "Файл";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(25, 68);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(39, 19);
            labelDate.TabIndex = 3;
            labelDate.Text = "Дата";
            // 
            // dateTimePickerReportDate
            // 
            dateTimePickerReportDate.Format = DateTimePickerFormat.Short;
            dateTimePickerReportDate.Location = new Point(127, 62);
            dateTimePickerReportDate.Name = "dateTimePickerReportDate";
            dateTimePickerReportDate.Size = new Size(121, 26);
            dateTimePickerReportDate.TabIndex = 4;
            // 
            // FormExpensesByCategoryReport
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(511, 186);
            Controls.Add(dateTimePickerReportDate);
            Controls.Add(labelDate);
            Controls.Add(labelFileName);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectFile);
            Name = "FormExpensesByCategoryReport";
            Text = "Траты по категорям";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSelectFile;
        private Button buttonBuild;
        private Label labelFileName;
        private Label labelDate;
        private DateTimePicker dateTimePickerReportDate;
    }
}