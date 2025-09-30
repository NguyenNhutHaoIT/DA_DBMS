using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class FrmMonHocEdit : Form
    {
        private string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private int? monHocID;

        public FrmMonHocEdit(int? id = null)
        {
            InitializeComponent();
            monHocID = id;
            if (id.HasValue) LoadData(id.Value);
        }

        private void LoadData(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM MonHoc WHERE MonHocID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtTenMon.Text = dr["TenMon"].ToString();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Tên môn học là bắt buộc!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd;
                if (monHocID == null)
                {
                    cmd = new SqlCommand("sp_ThemMonHoc", conn);
                }
                else
                {
                    cmd = new SqlCommand("sp_SuaMonHoc", conn);
                    cmd.Parameters.AddWithValue("@MonHocID", monHocID);
                }
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TenMon", txtTenMon.Text.Trim());
                cmd.ExecuteNonQuery();
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}
