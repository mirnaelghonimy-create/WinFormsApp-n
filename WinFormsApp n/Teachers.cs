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
    public partial class Teachers : Form
    {
       
        string connString = @"Data Source=DESKTOP-S51OSBP\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        public Teachers()
        {
            InitializeComponent();
        }

       
        private void LoadTeachersData()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "SELECT TeacherID, Name, Phone, Salary, ClassName FROM Teachers";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTeachers.DataSource = dt;

                    
                    if (dgvTeachers.Columns.Count > 0)
                    {
                        dgvTeachers.Columns["TeacherID"].HeaderText = "كود المدرس";
                        dgvTeachers.Columns["Name"].HeaderText = "الاسم";
                        dgvTeachers.Columns["Phone"].HeaderText = "رقم الهاتف";
                        dgvTeachers.Columns["Salary"].HeaderText = "الراتب";
                        dgvTeachers.Columns["ClassName"].HeaderText = "الفصل";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }
        }

        private void Teachers_Load_1(object sender, EventArgs e)
        {

            LoadTeachersData();
        }

        private void dgvTeachers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTeachers.Rows[e.RowIndex];
                txtTeacherID.Text = row.Cells[0].Value?.ToString();
                txtTeacherName.Text = row.Cells[1].Value?.ToString();
                txtTeacherPhone.Text = row.Cells[2].Value?.ToString();
                txtSalary.Text = row.Cells[3].Value?.ToString();
                txtTeacherClass.Text = row.Cells[4].Value?.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTeacherName.Text))
            {
                MessageBox.Show("برجاء إدخال اسم المدرس");
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "INSERT INTO Teachers (Name, Phone, Salary, ClassName) VALUES (@name, @phone, @salary, @class)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtTeacherName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtTeacherPhone.Text);
                    cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
                    cmd.Parameters.AddWithValue("@class", txtTeacherClass.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تمت الإضافة بنجاح ✅");

                    LoadTeachersData();
                    btnClear_Click(sender, e);
                }
                catch (Exception ex) { MessageBox.Show("خطأ في الإضافة: " + ex.Message); }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTeacherID.Text))
            {
                MessageBox.Show("برجاء اختيار مدرس من الجدول أولاً");
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "UPDATE Teachers SET Name=@name, Phone=@phone, Salary=@salary, ClassName=@class WHERE TeacherID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", txtTeacherID.Text);
                    cmd.Parameters.AddWithValue("@name", txtTeacherName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtTeacherPhone.Text);
                    cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
                    cmd.Parameters.AddWithValue("@class", txtTeacherClass.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تحديث بيانات المدرس بنجاح ✅");
                    LoadTeachersData();
                }
                catch (Exception ex) { MessageBox.Show("خطأ في التعديل: " + ex.Message); }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTeacherID.Text)) return;

            if (MessageBox.Show("هل أنتِ متأكدة من حذف هذا المدرس؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    try
                    {
                        string query = "DELETE FROM Teachers WHERE TeacherID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtTeacherID.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم الحذف بنجاح 🗑️");
                        LoadTeachersData();
                        btnClear_Click(sender, e);
                    }
                    catch (Exception ex) { MessageBox.Show("خطأ في الحذف: " + ex.Message); }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTeacherID.Clear();
            txtTeacherName.Clear();
            txtTeacherPhone.Clear();
            txtSalary.Clear();
            txtTeacherClass.Text = "";
            txtTeacherName.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "SELECT TeacherID, Name, Phone, Salary, ClassName FROM Teachers WHERE Name LIKE @search OR Phone LIKE @search";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTeachers.DataSource = dt;
                }
                catch { }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT TeacherID as [كود المدرس], 
                         Name as [الاسم], 
                         Phone as [رقم الهاتف], 
                         Salary as [الراتب], 
                         ClassName as [الفصل] 
                  FROM Teachers 
                  WHERE Name LIKE @search OR Phone LIKE @search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTeachers.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في بحث المدرسين: " + ex.Message);
                }
            }
        }
    }
}