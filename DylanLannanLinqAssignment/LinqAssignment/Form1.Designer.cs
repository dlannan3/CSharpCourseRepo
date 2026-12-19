namespace Module7IntroductoryLinq
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvStudents = new DataGridView();
            cboProgram = new ComboBox();
            nudMinimumGpa = new NumericUpDown();
            txtSearch = new TextBox();
            btnShowAll = new Button();
            btnFilterProgram = new Button();
            btnFilterGpa = new Button();
            btnSearch = new Button();
            btnSortName = new Button();
            btnSortGpa = new Button();
            btnSummary = new Button();
            lblResults = new Label();
            btnCombinedQuery = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinimumGpa).BeginInit();
            SuspendLayout();
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(193, 12);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(586, 331);
            dgvStudents.TabIndex = 0;
            cboProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProgram.FormattingEnabled = true;
            cboProgram.Location = new Point(66, 12);
            cboProgram.Name = "cboProgram";
            cboProgram.Size = new Size(121, 23);
            cboProgram.TabIndex = 1;
            nudMinimumGpa.DecimalPlaces = 2;
            nudMinimumGpa.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudMinimumGpa.Location = new Point(67, 41);
            nudMinimumGpa.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudMinimumGpa.Name = "nudMinimumGpa";
            nudMinimumGpa.Size = new Size(120, 23);
            nudMinimumGpa.TabIndex = 2;
            txtSearch.Location = new Point(66, 70);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(121, 23);
            txtSearch.TabIndex = 3;
            btnShowAll.Location = new Point(4, 99);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(75, 23);
            btnShowAll.TabIndex = 4;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnFilterProgram.Location = new Point(3, 128);
            btnFilterProgram.Name = "btnFilterProgram";
            btnFilterProgram.Size = new Size(101, 23);
            btnFilterProgram.TabIndex = 5;
            btnFilterProgram.Text = "Filter Program";
            btnFilterProgram.UseVisualStyleBackColor = true;
            btnFilterGpa.Location = new Point(4, 157);
            btnFilterGpa.Name = "btnFilterGpa";
            btnFilterGpa.Size = new Size(100, 23);
            btnFilterGpa.TabIndex = 6;
            btnFilterGpa.Text = "Filter GPA";
            btnFilterGpa.UseVisualStyleBackColor = true;
            btnSearch.Location = new Point(4, 186);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 23);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSortName.Location = new Point(4, 215);
            btnSortName.Name = "btnSortName";
            btnSortName.Size = new Size(100, 23);
            btnSortName.TabIndex = 8;
            btnSortName.Text = "Sort Name";
            btnSortName.UseVisualStyleBackColor = true;
            btnSortGpa.Location = new Point(4, 244);
            btnSortGpa.Name = "btnSortGpa";
            btnSortGpa.Size = new Size(100, 23);
            btnSortGpa.TabIndex = 9;
            btnSortGpa.Text = "Sort GPA";
            btnSortGpa.UseVisualStyleBackColor = true;
            btnSummary.Location = new Point(4, 273);
            btnSummary.Name = "btnSummary";
            btnSummary.Size = new Size(100, 23);
            btnSummary.TabIndex = 10;
            btnSummary.Text = "Summary";
            btnSummary.UseVisualStyleBackColor = true;
            lblResults.AutoSize = true;
            lblResults.Location = new Point(66, 360);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(38, 15);
            lblResults.TabIndex = 11;
            lblResults.Text = "label1";
            btnCombinedQuery.Location = new Point(3, 302);
            btnCombinedQuery.Name = "btnCombinedQuery";
            btnCombinedQuery.Size = new Size(121, 23);
            btnCombinedQuery.TabIndex = 12;
            btnCombinedQuery.Text = "Combined Query";
            btnCombinedQuery.UseVisualStyleBackColor = true;
            label1.AutoSize = true;
            label1.Location = new Point(4, 360);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 13;
            label1.Text = "Results:";
            label2.AutoSize = true;
            label2.Location = new Point(10, 15);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 14;
            label2.Text = "Program:";
            label3.AutoSize = true;
            label3.Location = new Point(10, 43);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 15;
            label3.Text = "Min GPA:";
            label4.AutoSize = true;
            label4.Location = new Point(10, 73);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 16;
            label4.Text = "Search";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 648);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCombinedQuery);
            Controls.Add(lblResults);
            Controls.Add(btnSummary);
            Controls.Add(btnSortGpa);
            Controls.Add(btnSortName);
            Controls.Add(btnSearch);
            Controls.Add(btnFilterGpa);
            Controls.Add(btnFilterProgram);
            Controls.Add(btnShowAll);
            Controls.Add(txtSearch);
            Controls.Add(nudMinimumGpa);
            Controls.Add(cboProgram);
            Controls.Add(dgvStudents);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinimumGpa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private ComboBox cboProgram;
        private NumericUpDown nudMinimumGpa;
        private TextBox txtSearch;
        private Button btnShowAll;
        private Button btnFilterProgram;
        private Button btnFilterGpa;
        private Button btnSearch;
        private Button btnSortName;
        private Button btnSortGpa;
        private Button btnSummary;
        private Label lblResults;
        private Button btnCombinedQuery;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
