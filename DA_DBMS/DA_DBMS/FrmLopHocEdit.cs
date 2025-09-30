using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class FrmLopHocEdit : Form
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";
        private int? lopID;

        public FrmLopHocEdit(int? id = null)
        {
            InitializeComponent();
            lopID = id;
            LoadGiaoVienChuNhiem();
            if (lopID.HasValue) LoadData();
        }

        private void LoadGiaoVienChuNhiem()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT GiaoVienID, HoTen FROM GiaoVien", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboGVCN.DataSource = dt;
                cboGVCN.DisplayMember = "HoTen";
                cboGVCN.ValueMember = "GiaoVienID";
                cboGVCN.SelectedIndex = -1;
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM LopHoc WHERE LopHocID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", lopID);
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txtTenLop.Text = rd["TenLop"].ToString();
                    numKhoi.Value = Convert.ToInt32(rd["Khoi"]);
                    txtNamHoc.Text = rd["NamHoc"].ToString();
                    if (rd["GiaoVienChuNhiemID"] != DBNull.Value)
                        cboGVCN.SelectedValue = Convert.ToInt32(rd["GiaoVienChuNhiemID"]);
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

                if (lopID.HasValue)
                {
                    cmd.CommandText = "sp_LopHoc_Sua";
                    cmd.Parameters.AddWithValue("@LopHocID", lopID);
                }
                else
                {
                    cmd.CommandText = "sp_LopHoc_Them";
                }

                cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text);
                cmd.Parameters.AddWithValue("@Khoi", (int)numKhoi.Value);
                cmd.Parameters.AddWithValue("@NamHoc", txtNamHoc.Text);
                if (cboGVCN.SelectedIndex >= 0)
                    cmd.Parameters.AddWithValue("@GiaoVienChuNhiemID", cboGVCN.SelectedValue);
                else
                    cmd.Parameters.AddWithValue("@GiaoVienChuNhiemID", DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            DialogResult = DialogResult.OK;
        }
    }
}
