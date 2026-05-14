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
    public partial class FormParents : Form
    {
        string connString = @"Data Source=DESKTOP-S51OSBP\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        public FormParents()
        {
            InitializeComponent();
        }

        private void LoadParentsData()
        {
            string query = @"SELECT ParentID as [كود ولي الأمر], 
                            Name as [الاسم], 
                            Phone as [التلفون], 
                            Address as [العنوان], 
                            JobTitle as [الوظيفة], 
                            Relationship as [صلة القرابة] 
                     FROM Parents";

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvParents.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message);
                }
            }
        }

        private void FormParents_Load(object sender, EventArgs e)
        {
            LoadParentsData();
        }

        
        private void ResetFields()
        {
            txtParentID.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            textBox1.Clear();
            txtJobTitle.Clear();

            
            txtRelationship.SelectedIndex = -1;
            txtRelationship.Text = ""; 

            txtFullName.Focus();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "INSERT INTO Parents (Name, Phone, Address, JobTitle, Relationship) VALUES (@name, @phone, @address, @job, @rel)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@address", textBox1.Text);
                    cmd.Parameters.AddWithValue("@job", txtJobTitle.Text);
                    cmd.Parameters.AddWithValue("@rel", txtRelationship.Text);  

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تمت الإضافة بنجاح!");
                    LoadParentsData();
                    ResetFields();
                }
            }
            catch (Exception ex) { MessageBox.Show("خطأ في الإضافة: " + ex.Message); }
        }

        private void dgvParents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvParents.Rows[e.RowIndex];

                txtParentID.Text = row.Cells[0].Value?.ToString();
                txtFullName.Text = row.Cells[1].Value?.ToString();
                txtPhone.Text = row.Cells[2].Value?.ToString();
                textBox1.Text = row.Cells[3].Value?.ToString();
                txtJobTitle.Text = row.Cells[4].Value?.ToString();
                txtRelationship.Text = row.Cells[5].Value?.ToString();
            }
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtParentID.Text))
            {
                MessageBox.Show("برجاء اختيار ولي أمر من الجدول أولاً");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "UPDATE Parents SET Name=@name, Phone=@phone, Address=@address, JobTitle=@job, Relationship=@rel WHERE ParentID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", txtParentID.Text);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@address", textBox1.Text);
                    cmd.Parameters.AddWithValue("@job", txtJobTitle.Text);
                    cmd.Parameters.AddWithValue("@rel", txtRelationship.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تحديث البيانات بنجاح ✅");

                    LoadParentsData();
                    ResetFields();
                }
            }
            catch (Exception ex) { MessageBox.Show("خطأ في التعديل: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtParentID.Text)) return;

            if (MessageBox.Show("هل أنتِ متأكدة من حذف هذا السجل؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connString))
                    {
                        string query = "DELETE FROM Parents WHERE ParentID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtParentID.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم الحذف بنجاح 🗑️");

                        LoadParentsData();
                        ResetFields();
                    }
                }
                catch (Exception ex) { MessageBox.Show("خطأ في الحذف: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT ParentID as [كود ولي الأمر], 
                            Name as [الاسم], 
                            Phone as [التلفون], 
                            Address as [العنوان], 
                            JobTitle as [الوظيفة], 
                            Relationship as [صلة القرابة] 
                     FROM Parents 
                     WHERE Name LIKE @search OR Phone LIKE @search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvParents.DataSource = dt;
                }
                catch (Exception ex)
                {
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }
    }



}