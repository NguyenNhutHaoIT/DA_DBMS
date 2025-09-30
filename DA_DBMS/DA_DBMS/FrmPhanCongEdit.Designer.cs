namespace DA_DBMS
{
    partial class FrmPhanCongEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblGiaoVien;
        private System.Windows.Forms.ComboBox cboGiaoVien;
        private System.Windows.Forms.Label lblMonHoc;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label lblLopHoc;
        private System.Windows.Forms.ComboBox cboLopHoc;
        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblGiaoVien = new System.Windows.Forms.Label();
            this.cboGiaoVien = new System.Windows.Forms.ComboBox();
            this.lblMonHoc = new System.Windows.Forms.Label();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.lblLopHoc = new System.Windows.Forms.Label();
            this.cboLopHoc = new System.Windows.Forms.ComboBox();
            this.lblNamHoc = new System.Windows.Forms.Label();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();

            this.SuspendLayout();
            // 
            // lblGiaoVien
            // 
            this.lblGiaoVien.Text = "Giáo viên *";
            this.lblGiaoVien.Location = new System.Drawing.Point(20, 20);
            // 
            // cboGiaoVien
            // 
            this.cboGiaoVien.Location = new System.Drawing.Point(120, 20);
            this.cboGiaoVien.Width = 200;
            // 
            // lblMonHoc
            // 
            this.lblMonHoc.Text = "Môn học *";
            this.lblMonHoc.Location = new System.Drawing.Point(20, 60);
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.Location = new System.Drawing.Point(120, 60);
            this.cboMonHoc.Width = 200;
            // 
            // lblLopHoc
            // 
            this.lblLopHoc.Text = "Lớp học *";
            this.lblLopHoc.Location = new System.Drawing.Point(20, 100);
            // 
            // cboLopHoc
            // 
            this.cboLopHoc.Location = new System.Drawing.Point(120, 100);
            this.cboLopHoc.Width = 200;
            // 
            // lblNamHoc
            // 
            this.lblNamHoc.Text = "Năm học *";
            this.lblNamHoc.Location = new System.Drawing.Point(20, 140);
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Location = new System.Drawing.Point(120, 140);
            this.txtNamHoc.Width = 200;
            // 
            // btnLuu
            // 
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Location = new System.Drawing.Point(120, 200);
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Location = new System.Drawing.Point(220, 200);
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // FrmPhanCongEdit
            // 
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.lblGiaoVien);
            this.Controls.Add(this.cboGiaoVien);
            this.Controls.Add(this.lblMonHoc);
            this.Controls.Add(this.cboMonHoc);
            this.Controls.Add(this.lblLopHoc);
            this.Controls.Add(this.cboLopHoc);
            this.Controls.Add(this.lblNamHoc);
            this.Controls.Add(this.txtNamHoc);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Text = "Thông tin phân công";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
