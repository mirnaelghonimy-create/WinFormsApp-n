namespace WinFormsApp_n
{
    partial class Form2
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
            panel1 = new Panel();
            button12 = new Button();
            button7 = new Button();
            button8 = new Button();
            btnParents = new Button();
            button10 = new Button();
            button11 = new Button();
            lblDashboardTitle = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            panel6 = new Panel();
            label4 = new Label();
            lblStudentsCount = new Label();
            panel4 = new Panel();
            label5 = new Label();
            lblClassesCount = new Label();
            panal6 = new Panel();
            label8 = new Label();
            lblTeachersNum = new Label();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            button6 = new Button();
            button4 = new Button();
            label12 = new Label();
            pnlDashboard = new Panel();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            mainPanel = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel4.SuspendLayout();
            panal6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            pnlDashboard.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(button12);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(btnParents);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(button11);
            panel1.Controls.Add(lblDashboardTitle);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(205, 527);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button12
            // 
            button12.BackColor = Color.FromArgb(0, 0, 64);
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button12.ForeColor = SystemColors.ButtonHighlight;
            button12.Location = new Point(5, 446);
            button12.Name = "button12";
            button12.Size = new Size(185, 29);
            button12.TabIndex = 17;
            button12.Text = "Log out";
            button12.TextAlign = ContentAlignment.MiddleLeft;
            button12.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(0, 0, 64);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = SystemColors.ButtonHighlight;
            button7.Location = new Point(5, 294);
            button7.Name = "button7";
            button7.Size = new Size(185, 29);
            button7.TabIndex = 16;
            button7.Text = "Classes";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(0, 0, 64);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = SystemColors.ButtonHighlight;
            button8.Location = new Point(3, 248);
            button8.Name = "button8";
            button8.Size = new Size(185, 29);
            button8.TabIndex = 15;
            button8.Text = " Teachers";
            button8.TextAlign = ContentAlignment.MiddleLeft;
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // btnParents
            // 
            btnParents.BackColor = Color.FromArgb(0, 0, 64);
            btnParents.FlatAppearance.BorderSize = 0;
            btnParents.FlatStyle = FlatStyle.Flat;
            btnParents.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnParents.ForeColor = SystemColors.ButtonHighlight;
            btnParents.Location = new Point(5, 203);
            btnParents.Name = "btnParents";
            btnParents.Size = new Size(185, 29);
            btnParents.TabIndex = 14;
            btnParents.Text = "Parents";
            btnParents.TextAlign = ContentAlignment.MiddleLeft;
            btnParents.UseVisualStyleBackColor = false;
            btnParents.Click += btnParents_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(0, 0, 64);
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button10.ForeColor = SystemColors.ButtonHighlight;
            button10.Location = new Point(5, 340);
            button10.Name = "button10";
            button10.Size = new Size(185, 29);
            button10.TabIndex = 13;
            button10.Text = "Fees";
            button10.TextAlign = ContentAlignment.MiddleLeft;
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.FromArgb(0, 0, 64);
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button11.ForeColor = SystemColors.ButtonHighlight;
            button11.Location = new Point(5, 156);
            button11.Name = "button11";
            button11.Size = new Size(185, 29);
            button11.TabIndex = 12;
            button11.Text = "Students";
            button11.TextAlign = ContentAlignment.MiddleLeft;
            button11.UseVisualStyleBackColor = false;
            button11.Click += btnStudents_Click;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.BackColor = Color.CornflowerBlue;
            lblDashboardTitle.FlatAppearance.BorderSize = 0;
            lblDashboardTitle.FlatStyle = FlatStyle.Flat;
            lblDashboardTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.ForeColor = SystemColors.ButtonHighlight;
            lblDashboardTitle.Location = new Point(5, 108);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(185, 29);
            lblDashboardTitle.TabIndex = 3;
            lblDashboardTitle.Text = " Dashboard";
            lblDashboardTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblDashboardTitle.UseVisualStyleBackColor = false;
            lblDashboardTitle.Click += btnDashboard_Click;
            lblDashboardTitle.Enter += lblDashboardTitle_Enter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.b3f4ba7505a619f3f4c1acbc8573e463_removebg_preview;
            pictureBox1.Location = new Point(5, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(63, 62);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(76, 56);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 2;
            label2.Text = " Nursery System";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe MDL2 Assets", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(55, 23);
            label1.Name = "label1";
            label1.Size = new Size(150, 23);
            label1.TabIndex = 1;
            label1.Text = " Little Blossoms";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 9);
            label3.Name = "label3";
            label3.Size = new Size(98, 23);
            label3.TabIndex = 1;
            label3.Text = " Dashboard";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(959, 37);
            panel2.TabIndex = 2;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(192, 255, 192);
            panel6.Controls.Add(label4);
            panel6.Controls.Add(lblStudentsCount);
            panel6.Location = new Point(21, 43);
            panel6.Name = "panel6";
            panel6.Size = new Size(284, 118);
            panel6.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(3, 13);
            label4.Name = "label4";
            label4.Size = new Size(86, 23);
            label4.TabIndex = 7;
            label4.Text = " Students";
            // 
            // lblStudentsCount
            // 
            lblStudentsCount.AutoSize = true;
            lblStudentsCount.Location = new Point(19, 65);
            lblStudentsCount.Name = "lblStudentsCount";
            lblStudentsCount.Size = new Size(21, 20);
            lblStudentsCount.TabIndex = 9;
            lblStudentsCount.Text = " 0";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(192, 255, 255);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(lblClassesCount);
            panel4.Location = new Point(630, 43);
            panel4.Name = "panel4";
            panel4.Size = new Size(294, 118);
            panel4.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(3, 13);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 7;
            label5.Text = " Classes";
            // 
            // lblClassesCount
            // 
            lblClassesCount.AutoSize = true;
            lblClassesCount.Location = new Point(19, 65);
            lblClassesCount.Name = "lblClassesCount";
            lblClassesCount.Size = new Size(17, 20);
            lblClassesCount.TabIndex = 9;
            lblClassesCount.Text = "0";
            // 
            // panal6
            // 
            panal6.BackColor = Color.FromArgb(192, 192, 255);
            panal6.Controls.Add(label8);
            panal6.Controls.Add(lblTeachersNum);
            panal6.Location = new Point(321, 43);
            panal6.Name = "panal6";
            panal6.Size = new Size(294, 118);
            panal6.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 0, 64);
            label8.Location = new Point(3, 13);
            label8.Name = "label8";
            label8.Size = new Size(82, 23);
            label8.TabIndex = 7;
            label8.Text = " Teachers";
            // 
            // lblTeachersNum
            // 
            lblTeachersNum.AutoSize = true;
            lblTeachersNum.Location = new Point(14, 65);
            lblTeachersNum.Name = "lblTeachersNum";
            lblTeachersNum.Size = new Size(17, 20);
            lblTeachersNum.TabIndex = 9;
            lblTeachersNum.Text = "0";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(18, 179);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(613, 336);
            dataGridView1.TabIndex = 11;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ButtonHighlight;
            panel3.Controls.Add(button6);
            panel3.Controls.Add(button4);
            panel3.Controls.Add(label12);
            panel3.ForeColor = SystemColors.ControlDarkDark;
            panel3.Location = new Point(648, 179);
            panel3.Name = "panel3";
            panel3.Size = new Size(276, 336);
            panel3.TabIndex = 12;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(255, 192, 255);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.FromArgb(0, 0, 64);
            button6.Location = new Point(9, 182);
            button6.Name = "button6";
            button6.Size = new Size(250, 67);
            button6.TabIndex = 5;
            button6.Text = "  KG2_A,B";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.LightGoldenrodYellow;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.FromArgb(0, 0, 64);
            button4.Location = new Point(12, 97);
            button4.Name = "button4";
            button4.Size = new Size(247, 69);
            button4.TabIndex = 3;
            button4.Text = " KG1_A,B";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(81, 24);
            label12.Name = "label12";
            label12.Size = new Size(114, 31);
            label12.TabIndex = 0;
            label12.Text = "Activities";
            // 
            // pnlDashboard
            // 
            pnlDashboard.Controls.Add(dataGridView1);
            pnlDashboard.Controls.Add(panel2);
            pnlDashboard.Controls.Add(panel3);
            pnlDashboard.Controls.Add(panel4);
            pnlDashboard.Controls.Add(panal6);
            pnlDashboard.Controls.Add(panel6);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(205, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(959, 527);
            pnlDashboard.TabIndex = 13;
            pnlDashboard.Paint += mainPanel_Paint_1;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // mainPanel
            // 
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1164, 527);
            mainPanel.TabIndex = 13;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 527);
            Controls.Add(pnlDashboard);
            Controls.Add(panel1);
            Controls.Add(mainPanel);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panal6.ResumeLayout(false);
            panal6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlDashboard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private Label label3;
        private Panel panel2;
        private Button lblDashboardTitle;
        private Panel panel6;
        private Label label4;
        private Label lblStudentsCount;
        private Panel panel4;
        private Label label5;
        private Label lblClassesCount;
        private Panel panal6;
        private Label label8;
        private Label lblTeachersNum;
        private DataGridView dataGridView1;
        private Panel panel3;
        private Button button6;
        private Button button4;
        private Label label12;
        private Button button7;
        private Button button8;
        private Button btnParents;
        private Button button10;
        private Button button11;
        private Button button12;
        private Panel pnlDashboard;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel mainPanel;
    }
}