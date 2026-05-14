using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp_n
{
    public partial class Activity1 : Form
    {
        string connString = @"Data Source=DESKTOP-S51OSBP\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        public Activity1()
        {
            InitializeComponent();
        }


     public string TargetClassName { get; set; }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "INSERT INTO Activities (ActivityName, ActivityDate, TargetClass) VALUES (@name, @date, @class)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name", txtactivities.Text.Trim());
                    cmd.Parameters.AddWithValue("@date", txtdate.Text.Trim());
                    cmd.Parameters.AddWithValue("@class", TargetClassName);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"تم إضافة نشاط لـ {TargetClassName} بنجاح ✅");
                    this.Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
        

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
