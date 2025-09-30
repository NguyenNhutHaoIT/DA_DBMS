namespace DA_DBMS
{
    partial class FrmMonHocEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTenMon = new System.Windows.Forms.Label();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTenMon
            // 
            this.lblTenMon.AutoSize = true;
            this.lblTenMon.Location = new System.Drawing.Point(30, 40);
            this.lblTenMon.Text = "Tên môn học *";
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(150, 37);
            this.txtTenMon.Width = 250;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(150, 100);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(250, 100);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // FrmMonHocEdit
            // 
            this.ClientSize = new System.Drawing.Size(450, 180);
            this.Controls.Add(this.lblTenMon);
            this.Controls.Add(this.txtTenMon);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Text = "Thông tin môn học";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
