using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class FrmLogin : Form
    {
        private readonly string connStr = "Data Source=localhost;Initial Catalog=GiaoVienNhanVien;Integrated Security=True";

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đủ Username và Password");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT dbo.fn_CheckLogin(@Username,@Password)", conn))
                {
                    cmd.Parameters.AddWithValue("@Username", user);
                    cmd.Parameters.AddWithValue("@Password", pass);

                    var role = cmd.ExecuteScalar()?.ToString();

                    if (string.IsNullOrEmpty(role) || role == "INVALID")
                    {
                        MessageBox.Show("Đăng nhập thất bại!");
                        return;
                    }

                    // ✅ mở FrmMain với thông tin đăng nhập
                    this.Hide();
                    FrmMain frm = new FrmMain(user, role);
                    frm.ShowDialog();
                    this.Close();
                }
            }
        }
    }
}
