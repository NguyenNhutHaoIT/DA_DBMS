using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class PhanCongControl : UserControl
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private string currentRole;
        private string currentUser;

        public PhanCongControl(string role, string user)
        {
            InitializeComponent();
            currentRole = role;
            currentUser = user;
            LoadData();
            ApplyRolePermissions();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM vw_PhanCong", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPhanCong.DataSource = dt;
            }
        }

        private void ApplyRolePermissions()
        {
            if (currentRole == "Admin")
            {
                btnThem.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            else
            {
                // Giáo viên và nhân viên chỉ được xem
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền thêm phân công.");
                return;
            }

            FrmPhanCongEdit frm = new FrmPhanCongEdit();
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền sửa phân công.");
                return;
            }

            if (dgvPhanCong.CurrentRow != null)
            {
                int pcID = Convert.ToInt32(dgvPhanCong.CurrentRow.Cells["PhanCongID"].Value);
                FrmPhanCongEdit frm = new FrmPhanCongEdit(pcID);
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xóa phân công.");
                return;
            }

            if (dgvPhanCong.CurrentRow != null)
            {
                int pcID = Convert.ToInt32(dgvPhanCong.CurrentRow.Cells["PhanCongID"].Value);
                DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa phân công này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand("sp_PhanCong_Xoa", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PhanCongID", pcID);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
            }
        }
    }
}
