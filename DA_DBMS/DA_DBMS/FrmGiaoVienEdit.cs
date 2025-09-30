using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class FrmGiaoVienEdit : Form
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private readonly int? giaoVienID;

        public FrmGiaoVienEdit(int? id = null)
        {
            InitializeComponent();
            giaoVienID = id;
            if (giaoVienID.HasValue) LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT * FROM GiaoVien WHERE GiaoVienID=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", giaoVienID.Value);
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txtHoTen.Text = rd["HoTen"].ToString();
                    dtpNgaySinh.Value = Convert.ToDateTime(rd["NgaySinh"]);
                    cboGioiTinh.SelectedIndex = Convert.ToInt32(rd["GioiTinh"]);
                    cboTrangThai.SelectedIndex = Convert.ToInt32(rd["TrangThai"]);
                    txtLoaiNV.Text = rd["LoaiNV"].ToString();
                    chkLaTuyenMoi.Checked = rd["LaTuyenMoi"] != DBNull.Value && (bool)rd["LaTuyenMoi"];
                    txtCMND.Text = rd["CMND_CCCD"].ToString();
                    txtSoDinhDanh.Text = rd["SoDinhDanhCaNhan"].ToString();
                    txtEmail.Text = rd["Email"].ToString();
                    txtDienThoai.Text = rd["DienThoai"].ToString();
                    txtDanToc.Text = rd["DanToc"].ToString();
                    txtTonGiao.Text = rd["TonGiao"].ToString();
                    chkDoanVien.Checked = rd["LaDoanVien"] != DBNull.Value && (bool)rd["LaDoanVien"];
                    chkDangVien.Checked = rd["LaDangVien"] != DBNull.Value && (bool)rd["LaDangVien"];
                    txtBHXH.Text = rd["SoSoBHXH"].ToString();
                    txtNoiThuongTru.Text = rd["NoiThuongTru"].ToString();
                    txtQueQuan.Text = rd["QueQuan"].ToString();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ tên là bắt buộc!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(giaoVienID.HasValue ? "sp_GiaoVien_Sua" : "sp_GiaoVien_Them", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                if (giaoVienID.HasValue)
                    cmd.Parameters.AddWithValue("@GiaoVienID", giaoVienID.Value);

                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.SelectedIndex);
                cmd.Parameters.AddWithValue("@TrangThai", cboTrangThai.SelectedIndex);
                cmd.Parameters.AddWithValue("@LoaiNV", txtLoaiNV.Text);
                cmd.Parameters.AddWithValue("@LaTuyenMoi", chkLaTuyenMoi.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@CMND_CCCD", string.IsNullOrWhiteSpace(txtCMND.Text) ? (object)DBNull.Value : txtCMND.Text);
                cmd.Parameters.AddWithValue("@SoDinhDanhCaNhan", string.IsNullOrWhiteSpace(txtSoDinhDanh.Text) ? (object)DBNull.Value : txtSoDinhDanh.Text);
                cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text);
                cmd.Parameters.AddWithValue("@DienThoai", string.IsNullOrWhiteSpace(txtDienThoai.Text) ? (object)DBNull.Value : txtDienThoai.Text);
                cmd.Parameters.AddWithValue("@DanToc", string.IsNullOrWhiteSpace(txtDanToc.Text) ? (object)DBNull.Value : txtDanToc.Text);
                cmd.Parameters.AddWithValue("@TonGiao", string.IsNullOrWhiteSpace(txtTonGiao.Text) ? (object)DBNull.Value : txtTonGiao.Text);
                cmd.Parameters.AddWithValue("@LaDoanVien", chkDoanVien.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@LaDangVien", chkDangVien.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@SoSoBHXH", string.IsNullOrWhiteSpace(txtBHXH.Text) ? (object)DBNull.Value : txtBHXH.Text);
                cmd.Parameters.AddWithValue("@NoiThuongTru", string.IsNullOrWhiteSpace(txtNoiThuongTru.Text) ? (object)DBNull.Value : txtNoiThuongTru.Text);
                cmd.Parameters.AddWithValue("@QueQuan", string.IsNullOrWhiteSpace(txtQueQuan.Text) ? (object)DBNull.Value : txtQueQuan.Text);

                conn.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                    this.DialogResult = DialogResult.OK;
                }
                catch (SqlException ex)
                {
                    // Xử lý lỗi trùng từ RAISERROR trong SQL
                    MessageBox.Show("Lỗi: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
