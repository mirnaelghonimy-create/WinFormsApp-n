namespace WinFormsApp_n
{
    partial class Teachers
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
            txtSearch = new TextBox();
            btnClear = new Button();
            txtSalary = new TextBox();
            btnDelete = new Button();
            btnSearch = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtTeacherClass = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            txtTeacherPhone = new TextBox();
            label6 = new Label();
            txtTeacherName = new TextBox();
            label5 = new Label();
            txtTeacherID = new TextBox();
            label4 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            dgvTeachers = new DataGridView();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(376, 46);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "  Search by name";
            txtSearch.Size = new Size(456, 40);
            txtSearch.TabIndex = 48;
            txtSearch.Click += txtSearch_TextChanged;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Orange;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(274, 442);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(72, 40);
            btnClear.TabIndex = 47;
            btnClear.Text = " Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(21, 306);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(325, 27);
            txtSalary.TabIndex = 46;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(192, 0, 0);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(186, 442);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 40);
            btnDelete.TabIndex = 45;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.Highlight;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ButtonHighlight;
            btnSearch.Location = new Point(838, 46);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(89, 40);
            btnSearch.TabIndex = 44;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Green;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(98, 442);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(82, 40);
            btnUpdate.TabIndex = 43;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Highlight;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(20, 442);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(72, 40);
            btnAdd.TabIndex = 42;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtTeacherClass
            // 
            txtTeacherClass.DropDownStyle = ComboBoxStyle.DropDownList;
            txtTeacherClass.FormattingEnabled = true;
            txtTeacherClass.Items.AddRange(new object[] { "KG1_A", "KG1_B", "KG2_A", "KG2_B" });
            txtTeacherClass.Location = new Point(21, 375);
            txtTeacherClass.Name = "txtTeacherClass";
            txtTeacherClass.Size = new Size(325, 28);
            txtTeacherClass.TabIndex = 41;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(21, 340);
            label8.Name = "label8";
            label8.Size = new Size(54, 25);
            label8.TabIndex = 40;
            label8.Text = "Class";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 273);
            label7.Name = "label7";
            label7.Size = new Size(70, 25);
            label7.TabIndex = 39;
            label7.Text = " Salary";
            // 
            // txtTeacherPhone
            // 
            txtTeacherPhone.Location = new Point(21, 236);
            txtTeacherPhone.Name = "txtTeacherPhone";
            txtTeacherPhone.Size = new Size(325, 27);
            txtTeacherPhone.TabIndex = 38;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 204);
            label6.Name = "label6";
            label6.Size = new Size(71, 25);
            label6.TabIndex = 37;
            label6.Text = " Phone";
            // 
            // txtTeacherName
            // 
            txtTeacherName.Location = new Point(21, 168);
            txtTeacherName.Name = "txtTeacherName";
            txtTeacherName.Size = new Size(325, 27);
            txtTeacherName.TabIndex = 36;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 139);
            label5.Name = "label5";
            label5.Size = new Size(62, 25);
            label5.TabIndex = 35;
            label5.Text = "Name";
            // 
            // txtTeacherID
            // 
            txtTeacherID.Enabled = false;
            txtTeacherID.Location = new Point(21, 104);
            txtTeacherID.Name = "txtTeacherID";
            txtTeacherID.ReadOnly = true;
            txtTeacherID.Size = new Size(325, 27);
            txtTeacherID.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 75);
            label4.Name = "label4";
            label4.Size = new Size(102, 25);
            label4.TabIndex = 33;
            label4.Text = "Teacher ID";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1016, 37);
            panel2.TabIndex = 32;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 7);
            label3.Name = "label3";
            label3.Size = new Size(80, 23);
            label3.TabIndex = 1;
            label3.Text = " Teachers";
            // 
            // dgvTeachers
            // 
            dgvTeachers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTeachers.Location = new Point(376, 104);
            dgvTeachers.Name = "dgvTeachers";
            dgvTeachers.RowHeadersWidth = 51;
            dgvTeachers.Size = new Size(551, 357);
            dgvTeachers.TabIndex = 31;
            dgvTeachers.CellClick += dgvTeachers_CellClick;
            // 
            // Teachers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 550);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(txtSalary);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtTeacherClass);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtTeacherPhone);
            Controls.Add(label6);
            Controls.Add(txtTeacherName);
            Controls.Add(label5);
            Controls.Add(txtTeacherID);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(dgvTeachers);
            Name = "Teachers";
            Text = "Teachers";
            Load += Teachers_Load_1;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnClear;
        private TextBox txtSalary;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnUpdate;
        private Button btnAdd;
        private ComboBox txtTeacherClass;
        private Label label8;
        private Label label7;
        private TextBox txtTeacherPhone;
        private Label label6;
        private TextBox txtTeacherName;
        private Label label5;
        private TextBox txtTeacherID;
        private Label label4;
        private Panel panel2;
        private Label label3;
        private DataGridView dgvTeachers;
    }
}