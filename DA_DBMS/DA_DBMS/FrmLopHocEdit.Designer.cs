namespace DA_DBMS
{
    partial class FrmLopHocEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTenLop;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.Label lblKhoi;
        private System.Windows.Forms.NumericUpDown numKhoi;
        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label lblGVCN;
        private System.Windows.Forms.ComboBox cboGVCN;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTenLop = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.lblKhoi = new System.Windows.Forms.Label();
            this.numKhoi = new System.Windows.Forms.NumericUpDown();
            this.lblNamHoc = new System.Windows.Forms.Label();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.lblGVCN = new System.Windows.Forms.Label();
            this.cboGVCN = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numKhoi)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTenLop
            // 
            this.lblTenLop.Text = "Tên lớp *";
            this.lblTenLop.Location = new System.Drawing.Point(20, 20);
            // 
            // txtTenLop
            // 
            this.txtTenLop.Location = new System.Drawing.Point(120, 20);
            this.txtTenLop.Width = 200;
            // 
            // lblKhoi
            // 
            this.lblKhoi.Text = "Khối *";
            this.lblKhoi.Location = new System.Drawing.Point(20, 60);
            // 
            // numKhoi
            // 
            this.numKhoi.Location = new System.Drawing.Point(120, 60);
            this.numKhoi.Minimum = 10;
            this.numKhoi.Maximum = 12;
            // 
            // lblNamHoc
            // 
            this.lblNamHoc.Text = "Năm học *";
            this.lblNamHoc.Location = new System.Drawing.Point(20, 100);
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Location = new System.Drawing.Point(120, 100);
            this.txtNamHoc.Width = 200;
            // 
            // lblGVCN
            // 
            this.lblGVCN.Text = "Giáo viên CN";
            this.lblGVCN.Location = new System.Drawing.Point(20, 140);
            // 
            // cboGVCN
            // 
            this.cboGVCN.Location = new System.Drawing.Point(120, 140);
            this.cboGVCN.Width = 200;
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
            // FrmLopHocEdit
            // 
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.lblTenLop);
            this.Controls.Add(this.txtTenLop);
            this.Controls.Add(this.lblKhoi);
            this.Controls.Add(this.numKhoi);
            this.Controls.Add(this.lblNamHoc);
            this.Controls.Add(this.txtNamHoc);
            this.Controls.Add(this.lblGVCN);
            this.Controls.Add(this.cboGVCN);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Text = "Thông tin lớp học";
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKhoi)).EndInit();
        }
    }
}
