using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class GiaoVienControl : UserControl
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private readonly string currentRole;
        private readonly string currentUser;

        public GiaoVienControl(string role, string username)
        {
            InitializeComponent();
            currentRole = role;
            currentUser = username;
            LoadData();
            ApplyRolePermissions();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT * FROM vw_GiaoVien where = ";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGiaoVien.DataSource = dt;
            }
        }

        private void ApplyRolePermissions()
        {
            //if (currentRole == "Admin")
            //{
            //    btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = true;
            //}
            //else if (currentRole == "GiaoVien" || currentRole == "NhanVien")
            //{
            //    btnThem.Enabled = btnXoa.Enabled = false;
            //    btnSua.Enabled = true; // chỉ được sửa thông tin của chính mình
            //}
            //else
            //{
            //    btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = false;
            //}
        }

        private int? GetSelectedGiaoVienID()
        {
            if (dgvGiaoVien.CurrentRow != null)
                return Convert.ToInt32(dgvGiaoVien.CurrentRow.Cells["GiaoVienID"].Value);
            return null;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền thêm giáo viên.");
                return;
            }

            FrmGiaoVienEdit frm = new FrmGiaoVienEdit();
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedGiaoVienID();
            if (id == null)
            {
                MessageBox.Show("Hãy chọn một giáo viên.");
                return;
            }

            // Nếu không phải admin thì chỉ được sửa chính mình
            if ((currentRole == "GiaoVien" || currentRole == "NhanVien") && currentUser != dgvGiaoVien.CurrentRow.Cells["Email"].Value.ToString())
            {
                MessageBox.Show("Bạn chỉ được sửa thông tin của chính mình.");
                return;
            }

            FrmGiaoVienEdit frm = new FrmGiaoVienEdit(id.Value);
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedGiaoVienID();
            if (id == null) return;

            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xóa giáo viên.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giáo viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("sp_GiaoVien_Xoa", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GiaoVienID", id.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                LoadData();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT * FROM vw_GiaoVien WHERE HoTen LIKE @kw OR Email LIKE @kw OR DienThoai LIKE @kw";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + txtTimKiem.Text.Trim() + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGiaoVien.DataSource = dt;
            }
        }
    }
}
