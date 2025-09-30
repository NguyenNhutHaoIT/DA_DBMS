using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class LopHocControl : UserControl
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private string currentRole;
        private string currentUser;

        public LopHocControl(string role, string user)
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
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM vw_LopHoc", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLopHoc.DataSource = dt;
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
                MessageBox.Show("Bạn không có quyền thêm lớp học.");
                return;
            }

            FrmLopHocEdit frm = new FrmLopHocEdit();
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền sửa lớp học.");
                return;
            }

            if (dgvLopHoc.CurrentRow != null)
            {
                int lopID = Convert.ToInt32(dgvLopHoc.CurrentRow.Cells["LopHocID"].Value);
                FrmLopHocEdit frm = new FrmLopHocEdit(lopID);
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xóa lớp học.");
                return;
            }

            if (dgvLopHoc.CurrentRow != null)
            {
                int lopID = Convert.ToInt32(dgvLopHoc.CurrentRow.Cells["LopHocID"].Value);
                DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa lớp học này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand("sp_LopHoc_Xoa", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@LopHocID", lopID);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
            }
        }
    }
}
