namespace WinFormsApp_n
{
    partial class Classes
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
            btnClearClass = new Button();
            btnDeleteClass = new Button();
            btnSearchClass = new Button();
            btnUpdateClass = new Button();
            btnAddClass = new Button();
            label7 = new Label();
            txtCapacity = new TextBox();
            label6 = new Label();
            txtClassName = new TextBox();
            label5 = new Label();
            txtClassesID = new TextBox();
            label4 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            dgvClasses = new DataGridView();
            cmbTeacher = new ComboBox();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClasses).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(376, 50);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "  Search by name";
            txtSearch.Size = new Size(456, 40);
            txtSearch.TabIndex = 66;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnClearClass
            // 
            btnClearClass.BackColor = Color.Orange;
            btnClearClass.FlatAppearance.BorderSize = 0;
            btnClearClass.FlatStyle = FlatStyle.Flat;
            btnClearClass.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearClass.ForeColor = SystemColors.ButtonHighlight;
            btnClearClass.Location = new Point(274, 446);
            btnClearClass.Name = "btnClearClass";
            btnClearClass.Size = new Size(72, 40);
            btnClearClass.TabIndex = 65;
            btnClearClass.Text = " Clear";
            btnClearClass.UseVisualStyleBackColor = false;
            btnClearClass.Click += btnClearClass_Click;
            // 
            // btnDeleteClass
            // 
            btnDeleteClass.BackColor = Color.FromArgb(192, 0, 0);
            btnDeleteClass.FlatAppearance.BorderSize = 0;
            btnDeleteClass.FlatStyle = FlatStyle.Flat;
            btnDeleteClass.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteClass.ForeColor = SystemColors.ButtonHighlight;
            btnDeleteClass.Location = new Point(186, 446);
            btnDeleteClass.Name = "btnDeleteClass";
            btnDeleteClass.Size = new Size(82, 40);
            btnDeleteClass.TabIndex = 63;
            btnDeleteClass.Text = "Delete";
            btnDeleteClass.UseVisualStyleBackColor = false;
            btnDeleteClass.Click += btnDeleteClass_Click;
            // 
            // btnSearchClass
            // 
            btnSearchClass.BackColor = SystemColors.Highlight;
            btnSearchClass.FlatAppearance.BorderSize = 0;
            btnSearchClass.FlatStyle = FlatStyle.Flat;
            btnSearchClass.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchClass.ForeColor = SystemColors.ButtonHighlight;
            btnSearchClass.Location = new Point(838, 50);
            btnSearchClass.Name = "btnSearchClass";
            btnSearchClass.Size = new Size(89, 40);
            btnSearchClass.TabIndex = 62;
            btnSearchClass.Text = "Search";
            btnSearchClass.UseVisualStyleBackColor = false;
            btnSearchClass.Click += txtSearch_TextChanged_1;
            // 
            // btnUpdateClass
            // 
            btnUpdateClass.BackColor = Color.Green;
            btnUpdateClass.FlatAppearance.BorderSize = 0;
            btnUpdateClass.FlatStyle = FlatStyle.Flat;
            btnUpdateClass.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateClass.ForeColor = SystemColors.ButtonHighlight;
            btnUpdateClass.Location = new Point(98, 446);
            btnUpdateClass.Name = "btnUpdateClass";
            btnUpdateClass.Size = new Size(82, 40);
            btnUpdateClass.TabIndex = 61;
            btnUpdateClass.Text = "Update";
            btnUpdateClass.UseVisualStyleBackColor = false;
            btnUpdateClass.Click += btnUpdateClass_Click;
            // 
            // btnAddClass
            // 
            btnAddClass.BackColor = SystemColors.Highlight;
            btnAddClass.FlatAppearance.BorderSize = 0;
            btnAddClass.FlatStyle = FlatStyle.Flat;
            btnAddClass.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddClass.ForeColor = SystemColors.ButtonHighlight;
            btnAddClass.Location = new Point(20, 446);
            btnAddClass.Name = "btnAddClass";
            btnAddClass.Size = new Size(72, 40);
            btnAddClass.TabIndex = 60;
            btnAddClass.Text = "Add";
            btnAddClass.UseVisualStyleBackColor = false;
            btnAddClass.Click += btnAddClass_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(20, 339);
            label7.Name = "label7";
            label7.Size = new Size(78, 25);
            label7.TabIndex = 57;
            label7.Text = "Teacher";
            // 
            // txtCapacity
            // 
            txtCapacity.Location = new Point(20, 282);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(325, 27);
            txtCapacity.TabIndex = 56;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(20, 250);
            label6.Name = "label6";
            label6.Size = new Size(85, 25);
            label6.TabIndex = 55;
            label6.Text = "Capacity";
            // 
            // txtClassName
            // 
            txtClassName.Location = new Point(21, 193);
            txtClassName.Name = "txtClassName";
            txtClassName.Size = new Size(325, 27);
            txtClassName.TabIndex = 54;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 164);
            label5.Name = "label5";
            label5.Size = new Size(109, 25);
            label5.TabIndex = 53;
            label5.Text = "Class Name";
            // 
            // txtClassesID
            // 
            txtClassesID.Enabled = false;
            txtClassesID.Location = new Point(21, 108);
            txtClassesID.Name = "txtClassesID";
            txtClassesID.ReadOnly = true;
            txtClassesID.Size = new Size(325, 27);
            txtClassesID.TabIndex = 52;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 79);
            label4.Name = "label4";
            label4.Size = new Size(96, 25);
            label4.TabIndex = 51;
            label4.Text = "Classes ID";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1011, 37);
            panel2.TabIndex = 50;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 7);
            label3.Name = "label3";
            label3.Size = new Size(64, 23);
            label3.TabIndex = 1;
            label3.Text = "Classes";
            // 
            // dgvClasses
            // 
            dgvClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClasses.Location = new Point(376, 108);
            dgvClasses.Name = "dgvClasses";
            dgvClasses.RowHeadersWidth = 51;
            dgvClasses.Size = new Size(551, 357);
            dgvClasses.TabIndex = 49;
            dgvClasses.CellClick += dgvClasses_CellClick;
            // 
            // cmbTeacher
            // 
            cmbTeacher.FormattingEnabled = true;
            cmbTeacher.Items.AddRange(new object[] { "KG1_A", "KG1_B", "KG2_A", "KG2_B" });
            cmbTeacher.Location = new Point(20, 372);
            cmbTeacher.Name = "cmbTeacher";
            cmbTeacher.Size = new Size(325, 28);
            cmbTeacher.TabIndex = 67;
            // 
            // Classes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1011, 540);
            Controls.Add(cmbTeacher);
            Controls.Add(txtSearch);
            Controls.Add(btnClearClass);
            Controls.Add(btnDeleteClass);
            Controls.Add(btnSearchClass);
            Controls.Add(btnUpdateClass);
            Controls.Add(btnAddClass);
            Controls.Add(label7);
            Controls.Add(txtCapacity);
            Controls.Add(label6);
            Controls.Add(txtClassName);
            Controls.Add(label5);
            Controls.Add(txtClassesID);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(dgvClasses);
            Name = "Classes";
            Text = "Classes";
            Load += Classes_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClasses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnClearClass;
        private Button btnDeleteClass;
        private Button btnSearchClass;
        private Button btnUpdateClass;
        private Button btnAddClass;
        private Label label7;
        private TextBox txtCapacity;
        private Label label6;
        private TextBox txtClassName;
        private Label label5;
        private TextBox txtClassesID;
        private Label label4;
        private Panel panel2;
        private Label label3;
        private DataGridView dgvClasses;
        private ComboBox cmbTeacher;
    }
}