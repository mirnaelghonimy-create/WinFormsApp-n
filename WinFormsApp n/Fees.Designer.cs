namespace WinFormsApp_n
{
    partial class Fees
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
            txtSearchFee = new TextBox();
            btnClearFee = new Button();
            btnDeleteFee = new Button();
            btnSearchFee = new Button();
            btnUpdateFee = new Button();
            btnAddFee = new Button();
            cmbStatus = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            txtAmount = new TextBox();
            label6 = new Label();
            txtStudent = new TextBox();
            label5 = new Label();
            txtFeesID = new TextBox();
            label4 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            dgvFees = new DataGridView();
            dtpPaidDate = new DateTimePicker();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFees).BeginInit();
            SuspendLayout();
            // 
            // txtSearchFee
            // 
            txtSearchFee.Location = new Point(374, 51);
            txtSearchFee.Multiline = true;
            txtSearchFee.Name = "txtSearchFee";
            txtSearchFee.PlaceholderText = "  Search by name";
            txtSearchFee.Size = new Size(456, 40);
            txtSearchFee.TabIndex = 66;
            txtSearchFee.Click += txtSearchFee_TextChanged;
            txtSearchFee.TextChanged += txtSearchFee_TextChanged;
            // 
            // btnClearFee
            // 
            btnClearFee.BackColor = Color.Orange;
            btnClearFee.FlatAppearance.BorderSize = 0;
            btnClearFee.FlatStyle = FlatStyle.Flat;
            btnClearFee.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearFee.ForeColor = SystemColors.ButtonHighlight;
            btnClearFee.Location = new Point(272, 447);
            btnClearFee.Name = "btnClearFee";
            btnClearFee.Size = new Size(72, 40);
            btnClearFee.TabIndex = 65;
            btnClearFee.Text = " Clear";
            btnClearFee.UseVisualStyleBackColor = false;
            btnClearFee.Click += btnClearFee_Click;
            // 
            // btnDeleteFee
            // 
            btnDeleteFee.BackColor = Color.FromArgb(192, 0, 0);
            btnDeleteFee.FlatAppearance.BorderSize = 0;
            btnDeleteFee.FlatStyle = FlatStyle.Flat;
            btnDeleteFee.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteFee.ForeColor = SystemColors.ButtonHighlight;
            btnDeleteFee.Location = new Point(184, 447);
            btnDeleteFee.Name = "btnDeleteFee";
            btnDeleteFee.Size = new Size(82, 40);
            btnDeleteFee.TabIndex = 63;
            btnDeleteFee.Text = "Delete";
            btnDeleteFee.UseVisualStyleBackColor = false;
            btnDeleteFee.Click += btnDeleteFee_Click;
            // 
            // btnSearchFee
            // 
            btnSearchFee.BackColor = SystemColors.Highlight;
            btnSearchFee.FlatAppearance.BorderSize = 0;
            btnSearchFee.FlatStyle = FlatStyle.Flat;
            btnSearchFee.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchFee.ForeColor = SystemColors.ButtonHighlight;
            btnSearchFee.Location = new Point(836, 51);
            btnSearchFee.Name = "btnSearchFee";
            btnSearchFee.Size = new Size(89, 40);
            btnSearchFee.TabIndex = 62;
            btnSearchFee.Text = "Search";
            btnSearchFee.UseVisualStyleBackColor = false;
            // 
            // btnUpdateFee
            // 
            btnUpdateFee.BackColor = Color.Green;
            btnUpdateFee.FlatAppearance.BorderSize = 0;
            btnUpdateFee.FlatStyle = FlatStyle.Flat;
            btnUpdateFee.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateFee.ForeColor = SystemColors.ButtonHighlight;
            btnUpdateFee.Location = new Point(96, 447);
            btnUpdateFee.Name = "btnUpdateFee";
            btnUpdateFee.Size = new Size(82, 40);
            btnUpdateFee.TabIndex = 61;
            btnUpdateFee.Text = "Update";
            btnUpdateFee.UseVisualStyleBackColor = false;
            btnUpdateFee.Click += btnUpdate_Click;
            // 
            // btnAddFee
            // 
            btnAddFee.BackColor = SystemColors.Highlight;
            btnAddFee.FlatAppearance.BorderSize = 0;
            btnAddFee.FlatStyle = FlatStyle.Flat;
            btnAddFee.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddFee.ForeColor = SystemColors.ButtonHighlight;
            btnAddFee.Location = new Point(18, 447);
            btnAddFee.Name = "btnAddFee";
            btnAddFee.Size = new Size(72, 40);
            btnAddFee.TabIndex = 60;
            btnAddFee.Text = "Add";
            btnAddFee.UseVisualStyleBackColor = false;
            btnAddFee.Click += btnAddFee_Click_1;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = SystemColors.ActiveBorder;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Paid ", "Pending" });
            cmbStatus.Location = new Point(19, 380);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(325, 28);
            cmbStatus.TabIndex = 59;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 345);
            label8.Name = "label8";
            label8.Size = new Size(65, 25);
            label8.TabIndex = 58;
            label8.Text = "Status";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(19, 278);
            label7.Name = "label7";
            label7.Size = new Size(52, 25);
            label7.TabIndex = 57;
            label7.Text = "Date";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(19, 241);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(325, 27);
            txtAmount.TabIndex = 56;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(19, 209);
            label6.Name = "label6";
            label6.Size = new Size(81, 25);
            label6.TabIndex = 55;
            label6.Text = "Amount";
            // 
            // txtStudent
            // 
            txtStudent.Location = new Point(19, 173);
            txtStudent.Name = "txtStudent";
            txtStudent.Size = new Size(325, 27);
            txtStudent.TabIndex = 54;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 144);
            label5.Name = "label5";
            label5.Size = new Size(79, 25);
            label5.TabIndex = 53;
            label5.Text = "Student";
            // 
            // txtFeesID
            // 
            txtFeesID.Enabled = false;
            txtFeesID.Location = new Point(19, 109);
            txtFeesID.Name = "txtFeesID";
            txtFeesID.ReadOnly = true;
            txtFeesID.Size = new Size(325, 27);
            txtFeesID.TabIndex = 52;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 80);
            label4.Name = "label4";
            label4.Size = new Size(76, 25);
            label4.TabIndex = 51;
            label4.Text = "Feed ID";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(997, 37);
            panel2.TabIndex = 50;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 7);
            label3.Name = "label3";
            label3.Size = new Size(44, 23);
            label3.TabIndex = 1;
            label3.Text = "Fees";
            // 
            // dgvFees
            // 
            dgvFees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFees.Location = new Point(374, 109);
            dgvFees.Name = "dgvFees";
            dgvFees.RowHeadersWidth = 51;
            dgvFees.Size = new Size(551, 357);
            dgvFees.TabIndex = 49;
            dgvFees.CellClick += dgvFees_CellClick_1;
            // 
            // dtpPaidDate
            // 
            dtpPaidDate.Format = DateTimePickerFormat.Short;
            dtpPaidDate.Location = new Point(19, 315);
            dtpPaidDate.Name = "dtpPaidDate";
            dtpPaidDate.Size = new Size(325, 27);
            dtpPaidDate.TabIndex = 67;
            // 
            // Fees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(997, 537);
            Controls.Add(dtpPaidDate);
            Controls.Add(txtSearchFee);
            Controls.Add(btnClearFee);
            Controls.Add(btnDeleteFee);
            Controls.Add(btnSearchFee);
            Controls.Add(btnUpdateFee);
            Controls.Add(btnAddFee);
            Controls.Add(cmbStatus);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtAmount);
            Controls.Add(label6);
            Controls.Add(txtStudent);
            Controls.Add(label5);
            Controls.Add(txtFeesID);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(dgvFees);
            Name = "Fees";
            Text = "Fees";
            Load += Fees_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearchFee;
        private Button btnClearFee;
        private Button btnDeleteFee;
        private Button btnSearchFee;
        private Button btnUpdateFee;
        private Button btnAddFee;
        private ComboBox cmbStatus;
        private Label label8;
        private Label label7;
        private TextBox txtAmount;
        private Label label6;
        private TextBox txtStudent;
        private Label label5;
        private TextBox txtFeesID;
        private Label label4;
        private Panel panel2;
        private Label label3;
        private DataGridView dgvFees;
        private DateTimePicker dtpPaidDate;
    }
}