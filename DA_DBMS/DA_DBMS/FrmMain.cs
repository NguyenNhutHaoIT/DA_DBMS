using System;
using System.Windows.Forms;

namespace DA_DBMS
{
    public partial class FrmMain : Form
    {
        private string currentUser;
        private string currentRole;

        public FrmMain(string username, string role)
        {
            InitializeComponent();
            currentUser = username;
            currentRole = role;

            lblWelcome.Text = $"Xin chào: {currentUser} ({currentRole})";
            LoadUI();
        }

        private void LoadUI()
        {
            
            btnGiaoVien.Enabled = true;
            btnMonHoc.Enabled = true;
            btnLopHoc.Enabled = true;
            btnPhanCong.Enabled = true;
        }

        private void btnGiaoVien_Click(object sender, EventArgs e)
        {
            GiaoVienControl gv = new GiaoVienControl(currentRole, currentUser);
            gv.Dock = DockStyle.Fill;
            panelMain.Controls.Clear();
            panelMain.Controls.Add(gv);
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
            MonHocControl mh = new MonHocControl(currentRole, currentUser);
            mh.Dock = DockStyle.Fill;
            panelMain.Controls.Clear();
            panelMain.Controls.Add(mh);
        }

        private void btnLopHoc_Click(object sender, EventArgs e)
        {
            LopHocControl lh = new LopHocControl(currentRole, currentUser);
            lh.Dock = DockStyle.Fill;
            panelMain.Controls.Clear();
            panelMain.Controls.Add(lh);
        }

        private void btnPhanCong_Click(object sender, EventArgs e)
        {
            PhanCongControl pc = new PhanCongControl(currentRole, currentUser);
            pc.Dock = DockStyle.Fill;
            panelMain.Controls.Clear();
            panelMain.Controls.Add(pc);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            // Ẩn form chính
            this.Hide();

            // Hiện lại form đăng nhập
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.ShowDialog();

            // Sau khi FrmLogin đóng, thoát luôn chương trình
            this.Close();

        }
    }
}
