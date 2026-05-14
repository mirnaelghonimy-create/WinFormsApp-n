using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp_n
{
    public partial class Fees : Form
    {
        string connString = @"Data Source=DESKTOP-S51OSBP\SQLEXPRESS; Initial Catalog=nursery; Integrated Security=True; TrustServerCertificate=True; Encrypt=False;";

        public Fees()
        {
            InitializeComponent();
        }

        private void LoadFeesData()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT f.FeeID as [كود العملية], 
                                            c.Name as [اسم الطفل], 
                                            f.Amount as [المبلغ], 
                                            f.PaidDate as [تاريخ الدفع], 
                                            f.Status as [الحالة]
                                     FROM Fees f
                                     INNER JOIN Children c ON f.ChildID = c.ChildID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvFees.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }
        }

        private void Fees_Load(object sender, EventArgs e)
        {
            LoadFeesData();
            if (cmbStatus.Items.Count == 0)
            {
                cmbStatus.Items.Add("مدفوع");
                cmbStatus.Items.Add("غير مدفوع");
                cmbStatus.Items.Add("جزئي");
            }
        }

        private void dgvFees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFees.Rows[e.RowIndex];
                txtStudent.Text = row.Cells["اسم الطفل"].Value.ToString();
                txtAmount.Text = row.Cells["المبلغ"].Value.ToString();
                dtpPaidDate.Value = Convert.ToDateTime(row.Cells["تاريخ الدفع"].Value);
                cmbStatus.Text = row.Cells["الحالة"].Value.ToString();
                txtStudent.Tag = row.Cells["كود العملية"].Value;
            }
        }

        private void btnAddFee_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudent.Text) || string.IsNullOrEmpty(txtAmount.Text))
            {
                MessageBox.Show("برجاء إدخال اسم الطفل والمبلغ المطلوب.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string getIDQuery = "SELECT ChildID FROM Children WHERE Name = @sName";
                    SqlCommand cmdGetID = new SqlCommand(getIDQuery, con);
                    cmdGetID.Parameters.AddWithValue("@sName", txtStudent.Text.Trim());
                    object result = cmdGetID.ExecuteScalar();

                    if (result != null)
                    {
                        int childID = Convert.ToInt32(result);
                        string insertQuery = "INSERT INTO Fees (ChildID, Amount, PaidDate, Status) VALUES (@cid, @amount, @date, @status)";
                        SqlCommand cmdInsert = new SqlCommand(insertQuery, con);
                        cmdInsert.Parameters.AddWithValue("@cid", childID);
                        cmdInsert.Parameters.AddWithValue("@amount", txtAmount.Text);
                        cmdInsert.Parameters.AddWithValue("@date", dtpPaidDate.Value);
                        cmdInsert.Parameters.AddWithValue("@status", cmbStatus.Text);

                        cmdInsert.ExecuteNonQuery();
                        MessageBox.Show("تم تسجيل عملية الدفع بنجاح ✅");
                        LoadFeesData();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("⚠️ هذا الطفل غير موجود! تأكدي من كتابة الاسم صحيحاً.");
                    }
                }
                catch (Exception ex) { MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message); }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtStudent.Tag == null) { MessageBox.Show("اختار سطر من الجدول أولاً"); return; }

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = "UPDATE Fees SET Amount=@amt, PaidDate=@dt, Status=@st WHERE FeeID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@amt", txtAmount.Text);
                    cmd.Parameters.AddWithValue("@dt", dtpPaidDate.Value);
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@id", txtStudent.Tag);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم التعديل بنجاح ✅");
                    LoadFeesData();
                    ClearFields();
                }
                catch (Exception ex) { MessageBox.Show("خطأ في التعديل: " + ex.Message); }
            }
        }


        private void btnDeleteFee_Click(object sender, EventArgs e)
        {
            if (txtStudent.Tag == null) { MessageBox.Show("اختار سطر من الجدول أولاً"); return; }

            if (MessageBox.Show("متأكدة من الحذف؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    try
                    {
                        string query = "DELETE FROM Fees WHERE FeeID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtStudent.Tag);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم الحذف بنجاح 🗑️");
                        LoadFeesData();
                        ClearFields();
                    }
                    catch (Exception ex) { MessageBox.Show("خطأ في الحذف: " + ex.Message); }
                }
            }
        }

        private void btnClearFee_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStudent.Clear();
            txtAmount.Clear();
            cmbStatus.SelectedIndex = -1;
            txtStudent.Tag = null;
            txtStudent.Focus();
        }


        private void dgvFees_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFees.Rows[e.RowIndex];

                txtStudent.Text = row.Cells["اسم الطفل"].Value?.ToString() ?? "";
                txtAmount.Text = row.Cells["المبلغ"].Value?.ToString() ?? "";

                if (row.Cells["تاريخ الدفع"].Value != DBNull.Value && row.Cells["تاريخ الدفع"].Value != null)
                {
                    dtpPaidDate.Value = Convert.ToDateTime(row.Cells["تاريخ الدفع"].Value);
                }
                else
                {
                    dtpPaidDate.Value = DateTime.Now;
                }


                cmbStatus.Text = row.Cells["الحالة"].Value?.ToString() ?? "";

                txtStudent.Tag = row.Cells["كود العملية"].Value;
            }
        }


     
       
           private void txtSearchFee_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT f.FeeID as [كود العملية], 
                                    c.Name as [اسم الطفل], 
                                    f.Amount as [المبلغ], 
                                    f.PaidDate as [تاريخ الدفع], 
                                    f.Status as [الحالة]
                             FROM Fees f
                             INNER JOIN Children c ON f.ChildID = c.ChildID
                             WHERE c.Name LIKE @search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearchFee.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFees.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("مشكلة في البحث: " + ex.Message);
                }
            }
        }
    }
    
}  
