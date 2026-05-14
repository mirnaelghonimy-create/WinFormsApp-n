namespace WinFormsApp_n
{
    partial class Activity1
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
            txtdate = new DateTimePicker();
            btncancel = new Button();
            btnAdd = new Button();
            txtactivities = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtdate
            // 
            txtdate.Format = DateTimePickerFormat.Short;
            txtdate.Location = new Point(109, 69);
            txtdate.Name = "txtdate";
            txtdate.Size = new Size(183, 27);
            txtdate.TabIndex = 27;
            // 
            // btncancel
            // 
            btncancel.BackColor = Color.Firebrick;
            btncancel.FlatAppearance.BorderSize = 0;
            btncancel.FlatStyle = FlatStyle.Flat;
            btncancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btncancel.ForeColor = SystemColors.ButtonHighlight;
            btncancel.Location = new Point(201, 118);
            btncancel.Name = "btncancel";
            btncancel.Size = new Size(91, 34);
            btncancel.TabIndex = 25;
            btncancel.Text = "Cancel";
            btncancel.UseVisualStyleBackColor = false;
            btncancel.Click += btncancel_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Highlight;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(109, 118);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(89, 34);
            btnAdd.TabIndex = 22;
            btnAdd.Text = " ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtactivities
            // 
            txtactivities.DropDownStyle = ComboBoxStyle.DropDownList;
            txtactivities.FormattingEnabled = true;
            txtactivities.Items.AddRange(new object[] { "Art", "Music", "Games" });
            txtactivities.Location = new Point(109, 23);
            txtactivities.Name = "txtactivities";
            txtactivities.Size = new Size(183, 28);
            txtactivities.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(41, 69);
            label3.Name = "label3";
            label3.Size = new Size(62, 25);
            label3.TabIndex = 24;
            label3.Text = "Date :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 22);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 23;
            label1.Text = "Activity :";
            // 
            // Activity1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 183);
            Controls.Add(txtdate);
            Controls.Add(btncancel);
            Controls.Add(btnAdd);
            Controls.Add(txtactivities);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "Activity1";
            Text = "4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker txtdate;
        private Button btncancel;
        private Button btnAdd;
        private ComboBox txtactivities;
        private Label label3;
        private Label label1;
    }
}