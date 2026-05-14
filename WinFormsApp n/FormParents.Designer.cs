namespace WinFormsApp_n
{
    partial class FormParents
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
            txtJobTitle = new TextBox();
            btnDelete = new Button();
            btnSearch = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtRelationship = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            txtPhone = new TextBox();
            label6 = new Label();
            txtFullName = new TextBox();
            label5 = new Label();
            txtParentID = new TextBox();
            label4 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            dgvParents = new DataGridView();
            textBox1 = new TextBox();
            label1 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParents).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(376, 53);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "  Search by name";
            txtSearch.Size = new Size(456, 40);
            txtSearch.TabIndex = 48;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Orange;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(274, 450);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(72, 40);
            btnClear.TabIndex = 47;
            btnClear.Text = " Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txtJobTitle
            // 
            txtJobTitle.Location = new Point(21, 387);
            txtJobTitle.Name = "txtJobTitle";
            txtJobTitle.Size = new Size(156, 27);
            txtJobTitle.TabIndex = 46;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(192, 0, 0);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(186, 450);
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
            btnSearch.Location = new Point(838, 53);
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
            btnUpdate.Location = new Point(98, 450);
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
            btnAdd.Location = new Point(20, 450);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(72, 40);
            btnAdd.TabIndex = 42;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtRelationship
            // 
            txtRelationship.FormattingEnabled = true;
            txtRelationship.Items.AddRange(new object[] { "أب", "أم", "عم", "عمة", "خال", "خالة", "جد", "جدة", "أخ", "أخت" });
            txtRelationship.Location = new Point(190, 388);
            txtRelationship.Name = "txtRelationship";
            txtRelationship.Size = new Size(156, 28);
            txtRelationship.TabIndex = 41;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(186, 354);
            label8.Name = "label8";
            label8.Size = new Size(118, 25);
            label8.TabIndex = 40;
            label8.Text = "Relationship";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(20, 354);
            label7.Name = "label7";
            label7.Size = new Size(90, 25);
            label7.TabIndex = 39;
            label7.Text = " Job Title";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(21, 242);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(325, 27);
            txtPhone.TabIndex = 38;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 209);
            label6.Name = "label6";
            label6.Size = new Size(145, 25);
            label6.TabIndex = 37;
            label6.Text = " Phone Number";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(21, 174);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(325, 27);
            txtFullName.TabIndex = 36;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 145);
            label5.Name = "label5";
            label5.Size = new Size(62, 25);
            label5.TabIndex = 35;
            label5.Text = "Name";
            // 
            // txtParentID
            // 
            txtParentID.Enabled = false;
            txtParentID.Location = new Point(21, 110);
            txtParentID.Name = "txtParentID";
            txtParentID.ReadOnly = true;
            txtParentID.Size = new Size(325, 27);
            txtParentID.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 81);
            label4.Name = "label4";
            label4.Size = new Size(92, 25);
            label4.TabIndex = 33;
            label4.Text = "Parent ID";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1049, 37);
            panel2.TabIndex = 32;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 7);
            label3.Name = "label3";
            label3.Size = new Size(67, 23);
            label3.TabIndex = 1;
            label3.Text = "Parents";
            // 
            // dgvParents
            // 
            dgvParents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParents.Location = new Point(376, 111);
            dgvParents.Name = "dgvParents";
            dgvParents.RowHeadersWidth = 51;
            dgvParents.Size = new Size(551, 357);
            dgvParents.TabIndex = 31;
            dgvParents.CellClick += dgvParents_CellClick;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(21, 312);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(325, 27);
            textBox1.TabIndex = 50;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 279);
            label1.Name = "label1";
            label1.Size = new Size(80, 25);
            label1.TabIndex = 49;
            label1.Text = "Address";
            // 
            // FormParents
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1049, 546);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(txtJobTitle);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtRelationship);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtPhone);
            Controls.Add(label6);
            Controls.Add(txtFullName);
            Controls.Add(label5);
            Controls.Add(txtParentID);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(dgvParents);
            Name = "FormParents";
            Text = "FormParents";
            Load += FormParents_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnClear;
        private TextBox txtJobTitle;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnUpdate;
        private Button btnAdd;
        private ComboBox txtRelationship;
        private Label label8;
        private Label label7;
        private TextBox txtPhone;
        private Label label6;
        private TextBox txtFullName;
        private Label label5;
        private TextBox txtParentID;
        private Label label4;
        private Panel panel2;
        private Label label3;
        private DataGridView dgvParents;
        private TextBox textBox1;
        private Label label1;
    }
}