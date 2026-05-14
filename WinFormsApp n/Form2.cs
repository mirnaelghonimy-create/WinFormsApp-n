using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp_n
{
    public partial class Form2 : Form
    {
        string connString = @"Data Source=.\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        Color defaultPanelColor = Color.FromArgb(24, 30, 54);
        Color activeBtnColor = Color.FromArgb(0, 126, 249);
        private Form activeForm = null;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            pnlDashboard.Visible = true;
            mainPanel.Visible = false;
            UpdateCounts();
            LoadActivitiesToGrid(); 
            HighlightControl(lblDashboardTitle);
        }

        private void OpenChildForm(Form childForm, object sender)
        {
            HighlightControl((Control)sender);
            pnlDashboard.Visible = false;
            mainPanel.Visible = true;
            mainPanel.BringToFront();

            if (activeForm != null) activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(childForm);
            childForm.Show();
        }

        private void HighlightControl(Control activeControl)
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is Button || ctrl is Label)
                    ctrl.BackColor = Color.Transparent;
            }
            activeControl.BackColor = activeBtnColor;
        }

        private void lblDashboardTitle_Click(object sender, EventArgs e)
        {
            if (activeForm != null) activeForm.Close();
            pnlDashboard.Visible = true;
            mainPanel.Visible = false;
            pnlDashboard.BringToFront();
            UpdateCounts();
            LoadActivitiesToGrid(); 
            HighlightControl((Control)sender);
        }

        private void button11_Click(object sender, EventArgs e) => OpenChildForm(new FormStudents(), sender);
        private void btnParents_Click(object sender, EventArgs e) => OpenChildForm(new FormParents(), sender);
        private void button8_Click(object sender, EventArgs e) => OpenChildForm(new Teachers(), sender);
        private void button7_Click(object sender, EventArgs e) => OpenChildForm(new Classes(), sender);
        private void button10_Click(object sender, EventArgs e) => OpenChildForm(new Fees(), sender);

      
          public void UpdateCounts()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();

                    string countStudents = "SELECT COUNT(*) FROM Children";
                    SqlCommand cmd1 = new SqlCommand(countStudents, con);
                    lblStudentsCount.Text = cmd1.ExecuteScalar().ToString();

                    string countTeachers = "SELECT COUNT(*) FROM Teachers";
                    SqlCommand cmd2 = new SqlCommand(countTeachers, con);
                    lblTeachersNum.Text = cmd2.ExecuteScalar().ToString();

                    string countClasses = "SELECT COUNT(*) FROM Classes";
                    SqlCommand cmd3 = new SqlCommand(countClasses, con);
                    lblClassesCount.Text = cmd3.ExecuteScalar().ToString();

                }
                catch (Exception ex)
                {;
                }
            }
        }
        

       
           private void button4_Click(object sender, EventArgs e)
        {
            Activity1 frm = new Activity1();
            frm.TargetClassName = "KG1"; 
            frm.ShowDialog();
            LoadActivitiesToGrid(); 
        }
       
       
           public void LoadActivitiesToGrid()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    
                    string query = "SELECT ActivityName as [النشاط], ActivityDate as [التاريخ], TargetClass as [الفصل] FROM Activities ORDER BY ActivityID DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch { }
            }
        }
        

        

        private void btnStudents_Click(object sender, EventArgs e) => button11_Click(sender, e);
        private void btnDashboard_Click(object sender, EventArgs e) => lblDashboardTitle_Click(sender, e);

        
        private void mainPanel_Paint_1(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
       
            private void button6_Click(object sender, EventArgs e)
        {
            Activity1 frm = new Activity1();
            frm.TargetClassName = "KG2"; 
            frm.ShowDialog();
            LoadActivitiesToGrid();  
        } 
        private void lblDashboardTitle_Enter(object sender, EventArgs e)
        {
                
        }
    }

}