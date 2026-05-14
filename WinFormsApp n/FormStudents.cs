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
    public partial class FormStudents : Form
    {
        string connString = @"Data Source=DESKTOP-S51OSBP\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        public FormStudents()
        {
            InitializeComponent();
        }


        private void FormStudents_Load(object sender, EventArgs e)
        {
            LoadStudentsData(); 
            FillComboBoxes();
        }

        public void LoadStudentsData()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string query = @"SELECT s.ChildID as [ID], s.Name as [الاسم], s.Age as [السن], 
                             s.ParentID as [ولي الأمر], c.ClassName as [الفصل]
                             FROM Children s
                             LEFT JOIN Classes c ON s.ClassID = c.ClassID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStudents.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
            }
        }




        private void FillComboBoxes()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter daClass = new SqlDataAdapter("SELECT ClassID, ClassName FROM Classes", con);
                    DataTable dtClass = new DataTable();
                    daClass.Fill(dtClass);
                    cmbClass.DataSource = dtClass;
                    cmbClass.DisplayMember = "ClassName";
                    cmbClass.ValueMember = "ClassID";


                }
                catch (Exception ex) { MessageBox.Show("خطأ في ملء القوائم: " + ex.Message); }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("من فضلك ادخلي اسم الطالب وسنه أولاً");
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO Children (Name, Age, ClassID, ParentID) VALUES (@name, @age, @classID, @parentID)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Text));
                    cmd.Parameters.AddWithValue("@classID", cmbClass.SelectedValue);
                    cmd.Parameters.AddWithValue("@parentID", txtParentName.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تمت إضافة البرعم الصغير بنجاح! 🌸");
                    LoadStudentsData();
                    ClearFields();
                }
                catch (Exception ex) { MessageBox.Show("خطأ في الإضافة: " + ex.Message); }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentID.Text))
            {
                MessageBox.Show("اختاري الطالب اللي عايزة تحذفيه من الجدول الأول");
                return;
            }

            var confirmResult = MessageBox.Show("هل أنتي متأكدة من حذف هذا الطالب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM Children WHERE ChildID = @id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtStudentID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("تم حذف الطالب بنجاح");
                        LoadStudentsData();
                        ClearFields();
                    }
                    catch (Exception ex) { MessageBox.Show("مش قادرة أحذف الطالب ده: " + ex.Message); }
                }
            }
        }

     
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtName.Clear();
            txtAge.Clear();
            if (cmbClass.Items.Count > 0) cmbClass.SelectedIndex = 0;
            txtParentName.Clear();
        }

       
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells["ID"].Value.ToString();
                txtName.Text = row.Cells["الاسم"].Value.ToString();
                txtAge.Text = row.Cells["السن"].Value.ToString();

                cmbClass.Text = row.Cells["الفصل"].Value.ToString();
                txtParentName.Text = row.Cells["ولي الأمر"].Value.ToString();
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentID.Text))
            {
                MessageBox.Show("من فضلك اختاري الطالب من الجدول الأول عشان نعدل بياناته");
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();

                    string query = @"UPDATE Children 
                             SET Name = @name, 
                                 Age = @age, 
                                 ClassID = @classID, 
                                 ParentID = @parentName 
                             WHERE ChildID = @id";

                    SqlCommand cmd = new SqlCommand(query, con);



                    cmd.Parameters.AddWithValue("@id", txtStudentID.Text);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Text));
                    cmd.Parameters.AddWithValue("@classID", cmbClass.SelectedValue);
                    cmd.Parameters.AddWithValue("@parentName", txtParentName.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("تم تحديث بيانات البرعم بنجاح! ✨");


                    LoadStudentsData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء التعديل: " + ex.Message);
                }
            }
        }



        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();

                    string query = @"SELECT s.ChildID as [ID], s.Name as [الاسم], s.Age as [السن], 
                             s.ParentID as [ولي الأمر], c.ClassName as [الفصل]
                             FROM Children s
                             LEFT JOIN Classes c ON s.ClassID = c.ClassID
                             WHERE s.Name LIKE @searchName";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@searchName", "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStudents.DataSource = dt;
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


