using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class MonHocControl : UserControl
    {
        private string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private string role;
        private string username;

        public MonHocControl(string role, string username)
        {
            InitializeComponent();
            this.role = role;
            this.username = username;
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM vw_MonHoc", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMonHoc.DataSource = dt;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (role != "Admin")
            {
                MessageBox.Show("Bạn không có quyền thêm môn học!");
                return;
            }

            FrmMonHocEdit frm = new FrmMonHocEdit(null);
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (role != "Admin")
            {
                MessageBox.Show("Bạn không có quyền sửa môn học!");
                return;
            }

            if (dgvMonHoc.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvMonHoc.CurrentRow.Cells["MonHocID"].Value);

            FrmMonHocEdit frm = new FrmMonHocEdit(id);
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (role != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xóa môn học!");
                return;
            }

            if (dgvMonHoc.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvMonHoc.CurrentRow.Cells["MonHocID"].Value);

            if (MessageBox.Show("Bạn có chắc muốn xóa môn học này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaMonHoc", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MonHocID", id);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
    }
}
