using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class FrmPhanCongEdit : Form
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private int? pcID;

        public FrmPhanCongEdit(int? id = null)
        {
            InitializeComponent();
            pcID = id;
            LoadGiaoVien();
            LoadMonHoc();
            LoadLopHoc();
            if (pcID.HasValue) LoadData();
        }

        private void LoadGiaoVien()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT GiaoVienID, HoTen FROM GiaoVien", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboGiaoVien.DataSource = dt;
                cboGiaoVien.DisplayMember = "HoTen";
                cboGiaoVien.ValueMember = "GiaoVienID";
                cboGiaoVien.SelectedIndex = -1;
            }
        }

        private void LoadMonHoc()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT MonHocID, TenMon FROM MonHoc", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboMonHoc.DataSource = dt;
                cboMonHoc.DisplayMember = "TenMon";
                cboMonHoc.ValueMember = "MonHocID";
                cboMonHoc.SelectedIndex = -1;
            }
        }

        private void LoadLopHoc()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT LopHocID, TenLop FROM LopHoc", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboLopHoc.DataSource = dt;
                cboLopHoc.DisplayMember = "TenLop";
                cboLopHoc.ValueMember = "LopHocID";
                cboLopHoc.SelectedIndex = -1;
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM PhanCong WHERE PhanCongID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", pcID);
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    cboGiaoVien.SelectedValue = Convert.ToInt32(rd["GiaoVienID"]);
                    cboMonHoc.SelectedValue = Convert.ToInt32(rd["MonHocID"]);
                    cboLopHoc.SelectedValue = Convert.ToInt32(rd["LopHocID"]);
                    txtNamHoc.Text = rd["NamHoc"].ToString();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;

                if (pcID.HasValue)
                {
                    cmd.CommandText = "sp_PhanCong_Sua";
                    cmd.Parameters.AddWithValue("@PhanCongID", pcID);
                }
                else
                {
                    cmd.CommandText = "sp_PhanCong_Them";
                }

                cmd.Parameters.AddWithValue("@GiaoVienID", cboGiaoVien.SelectedValue);
                cmd.Parameters.AddWithValue("@MonHocID", cboMonHoc.SelectedValue);
                cmd.Parameters.AddWithValue("@LopHocID", cboLopHoc.SelectedValue);
                cmd.Parameters.AddWithValue("@NamHoc", txtNamHoc.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            DialogResult = DialogResult.OK;
        }
    }
}
