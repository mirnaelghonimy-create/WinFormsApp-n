using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp_n
{
    public partial class Classes : Form
    {
        string connString = @"Data Source=DESKTOP-S51OSBP\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        public Classes()
        {
            InitializeComponent();
        }

        private void LoadClassesData()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT c.ClassID as [كود الفصل], 
                                            c.ClassName as [اسم الفصل], 
                                            c.Capacity as [السعة], 
                                            t.Name as [المدرس المسئول],
                                            c.TeacherID  -- نحتاجه مخفي لاستخدامه في الكومبو بوكس
                                     FROM Classes c
                                     LEFT JOIN Teachers t ON c.TeacherID = t.TeacherID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvClasses.DataSource = dt;

                    if (dgvClasses.Columns.Contains("TeacherID"))
                        dgvClasses.Columns["TeacherID"].Visible = false;
                }
                catch (Exception ex) { MessageBox.Show("خطأ في التحميل: " + ex.Message); }
            }
        }

        private void FillTeachersCombo()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "SELECT TeacherID, Name FROM Teachers";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbTeacher.DataSource = dt;
                    cmbTeacher.DisplayMember = "Name";
                    cmbTeacher.ValueMember = "TeacherID";
                    cmbTeacher.SelectedIndex = -1;
                }
                catch (Exception ex) { MessageBox.Show("خطأ في جلب المدرسين: " + ex.Message); }
            }
        }

        private void Classes_Load(object sender, EventArgs e)
        {
            FillTeachersCombo();
            LoadClassesData();
        }

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtClassName.Text)) { MessageBox.Show("برجاء إدخال اسم الفصل"); return; }
            if (cmbTeacher.SelectedValue == null) { MessageBox.Show("برجاء اختيار مدرس"); return; }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "INSERT INTO Classes (ClassName, Capacity, TeacherID) VALUES (@name, @cap, @teacherID)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtClassName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cap", txtCapacity.Text.Trim());
                    cmd.Parameters.AddWithValue("@teacherID", cmbTeacher.SelectedValue);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم إضافة الفصل بنجاح ✅");
                    LoadClassesData();
                    ClearFields();
                }
                catch (Exception ex) { MessageBox.Show("خطأ في الإضافة: " + ex.Message); }
            }
        }

        private void btnUpdateClass_Click(object sender, EventArgs e)
        {
            if (dgvClasses.CurrentRow == null) { MessageBox.Show("اختر فصلاً من الجدول أولاً"); return; }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "UPDATE Classes SET ClassName=@name, Capacity=@cap, TeacherID=@teacherID WHERE ClassID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name", txtClassName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cap", txtCapacity.Text.Trim());
                    cmd.Parameters.AddWithValue("@teacherID", cmbTeacher.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", dgvClasses.CurrentRow.Cells[0].Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم التعديل بنجاح ✅");
                    LoadClassesData();
                    ClearFields();
                }
                catch (Exception ex) { MessageBox.Show("خطأ في التعديل: " + ex.Message); }
            }
        }

       


        private void dgvClasses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvClasses.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvClasses.Rows[e.RowIndex];

                txtClassesID.Text = row.Cells[0].Value?.ToString();
                txtClassName.Text = row.Cells[1].Value?.ToString();
                txtCapacity.Text = row.Cells[2].Value?.ToString();

                if (row.Cells[3].Value != null)
                    cmbTeacher.Text = row.Cells[3].Value.ToString();
            }

        }

        private void btnDeleteClass_Click(object sender, EventArgs e)
        {
            if (dgvClasses.CurrentRow == null) return;

            var result = MessageBox.Show("هل أنتِ متأكدة من حذف هذا الفصل؟", "تأكيد", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    try
                    {
                        string query = "DELETE FROM Classes WHERE ClassID = @id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", dgvClasses.CurrentRow.Cells[0].Value);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم حذف الفصل 🗑️");
                        LoadClassesData();
                        ClearFields();
                    }
                    catch (Exception ex) { MessageBox.Show("لا يمكن الحذف (قد يكون الفصل مرتبطاً بطلاب): " + ex.Message); }
                }
            }
        }

        private void ClearFields()
        {
            txtClassesID.Clear();
            txtClassName.Clear();
            txtCapacity.Clear();
            cmbTeacher.SelectedIndex = -1;
            txtClassName.Focus();
        }

        private void btnClearClass_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadClassesData();
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                   
                    string query = @"SELECT c.ClassID as [كود الفصل], 
                                    c.ClassName as [اسم الفصل], 
                                    c.Capacity as [السعة], 
                                    t.Name as [المدرس المسئول]
                             FROM Classes c
                             LEFT JOIN Teachers t ON c.TeacherID = t.TeacherID
                             WHERE c.ClassName LIKE @search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvClasses.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("مشكلة في السيرش: " + ex.Message);
                }
            }
        }
    }
    
    
}