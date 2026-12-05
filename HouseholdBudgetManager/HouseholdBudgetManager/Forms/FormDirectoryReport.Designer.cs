namespace HouseholdBudgetManager.Forms
{
    partial class FormDirectoryReport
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
            checkBoxMembers = new CheckBox();
            checkBoxBudgetCategories = new CheckBox();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // checkBoxMembers
            // 
            checkBoxMembers.AutoSize = true;
            checkBoxMembers.Location = new Point(12, 26);
            checkBoxMembers.Name = "checkBoxMembers";
            checkBoxMembers.Size = new Size(111, 23);
            checkBoxMembers.TabIndex = 0;
            checkBoxMembers.Text = "Члены семьи";
            checkBoxMembers.UseVisualStyleBackColor = true;
            // 
            // checkBoxBudgetCategories
            // 
            checkBoxBudgetCategories.AutoSize = true;
            checkBoxBudgetCategories.Location = new Point(12, 55);
            checkBoxBudgetCategories.Name = "checkBoxBudgetCategories";
            checkBoxBudgetCategories.Size = new Size(132, 23);
            checkBoxBudgetCategories.TabIndex = 1;
            checkBoxBudgetCategories.Text = "Статьи бюджета";
            checkBoxBudgetCategories.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(247, 41);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(123, 26);
            buttonBuild.TabIndex = 2;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 150);
            Controls.Add(buttonBuild);
            Controls.Add(checkBoxBudgetCategories);
            Controls.Add(checkBoxMembers);
            Name = "FormDirectoryReport";
            Text = "Отчет";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxMembers;
        private CheckBox checkBoxBudgetCategories;
        private Button buttonBuild;
    }
}