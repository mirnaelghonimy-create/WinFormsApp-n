namespace WinFormsApp_n
{
    partial class FormStudents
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
            dgvStudents = new DataGridView();
            panel2 = new Panel();
            label3 = new Label();
            label4 = new Label();
            txtStudentID = new TextBox();
            txtName = new TextBox();
            label5 = new Label();
            txtAge = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cmbClass = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnSearch = new Button();
            btnDelete = new Button();
            txtParentName = new TextBox();
            btnClear = new Button();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(376, 110);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(551, 357);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1056, 37);
            panel2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 7);
            label3.Name = "label3";
            label3.Size = new Size(77, 23);
            label3.TabIndex = 1;
            label3.Text = "Students";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 81);
            label4.Name = "label4";
            label4.Size = new Size(103, 25);
            label4.TabIndex = 5;
            label4.Text = "Student ID";
            // 
            // txtStudentID
            // 
            txtStudentID.Enabled = false;
            txtStudentID.Location = new Point(21, 110);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.ReadOnly = true;
            txtStudentID.Size = new Size(325, 27);
            txtStudentID.TabIndex = 10;
            // 
            // txtName
            // 
            txtName.Location = new Point(21, 174);
            txtName.Name = "txtName";
            txtName.Size = new Size(325, 27);
            txtName.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 145);
            label5.Name = "label5";
            label5.Size = new Size(62, 25);
            label5.TabIndex = 14;
            label5.Text = "Name";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(21, 242);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(325, 27);
            txtAge.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 207);
            label6.Name = "label6";
            label6.Size = new Size(46, 25);
            label6.TabIndex = 16;
            label6.Text = "Age";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 279);
            label7.Name = "label7";
            label7.Size = new Size(68, 25);
            label7.TabIndex = 18;
            label7.Text = "Parent";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(21, 346);
            label8.Name = "label8";
            label8.Size = new Size(54, 25);
            label8.TabIndex = 20;
            label8.Text = "Class";
            // 
            // cmbClass
            // 
            cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClass.FormattingEnabled = true;
            cmbClass.Location = new Point(21, 381);
            cmbClass.Name = "cmbClass";
            cmbClass.Size = new Size(325, 28);
            cmbClass.TabIndex = 21;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Highlight;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(20, 448);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(72, 40);
            btnAdd.TabIndex = 22;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Green;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(98, 448);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(82, 40);
            btnUpdate.TabIndex = 25;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.Highlight;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ButtonHighlight;
            btnSearch.Location = new Point(838, 52);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(89, 40);
            btnSearch.TabIndex = 26;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(192, 0, 0);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(186, 448);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 40);
            btnDelete.TabIndex = 27;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtParentName
            // 
            txtParentName.Location = new Point(21, 312);
            txtParentName.Name = "txtParentName";
            txtParentName.Size = new Size(325, 27);
            txtParentName.TabIndex = 28;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Orange;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(274, 448);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(72, 40);
            btnClear.TabIndex = 29;
            btnClear.Text = " Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(376, 52);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "  Search by name";
            txtSearch.Size = new Size(456, 40);
            txtSearch.TabIndex = 30;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // FormStudents
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1056, 543);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(txtParentName);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbClass);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtAge);
            Controls.Add(label6);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(txtStudentID);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(dgvStudents);
            Name = "FormStudents";
            Text = "FormStudents";
            Load += FormStudents_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private Panel panel2;
        private Label label3;
        private Label label4;
        private TextBox txtStudentID;
        private TextBox txtName;
        private Label label5;
        private TextBox txtAge;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cmbClass;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnSearch;
        private Button btnDelete;
        private TextBox txtParentName;
        private Button btnClear;
        private TextBox txtSearch;
    }
}