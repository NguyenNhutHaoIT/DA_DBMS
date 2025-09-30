namespace DA_DBMS
{
    partial class FrmGiaoVienEdit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblLoaiNV = new System.Windows.Forms.Label();
            this.txtLoaiNV = new System.Windows.Forms.TextBox();
            this.chkLaTuyenMoi = new System.Windows.Forms.CheckBox();
            this.lblCMND = new System.Windows.Forms.Label();
            this.txtCMND = new System.Windows.Forms.TextBox();
            this.lblSoDinhDanh = new System.Windows.Forms.Label();
            this.txtSoDinhDanh = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDienThoai = new System.Windows.Forms.Label();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.lblDanToc = new System.Windows.Forms.Label();
            this.txtDanToc = new System.Windows.Forms.TextBox();
            this.lblTonGiao = new System.Windows.Forms.Label();
            this.txtTonGiao = new System.Windows.Forms.TextBox();
            this.chkDoanVien = new System.Windows.Forms.CheckBox();
            this.chkDangVien = new System.Windows.Forms.CheckBox();
            this.lblBHXH = new System.Windows.Forms.Label();
            this.txtBHXH = new System.Windows.Forms.TextBox();
            this.lblNoiThuongTru = new System.Windows.Forms.Label();
            this.txtNoiThuongTru = new System.Windows.Forms.TextBox();
            this.lblQueQuan = new System.Windows.Forms.Label();
            this.txtQueQuan = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(30, 20);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(82, 16);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên *:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(150, 17);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(250, 22);
            this.txtHoTen.TabIndex = 1;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(30, 55);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(74, 16);
            this.lblNgaySinh.TabIndex = 2;
            this.lblNgaySinh.Text = "Ngày sinh *:";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Location = new System.Drawing.Point(150, 50);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(250, 22);
            this.dtpNgaySinh.TabIndex = 3;
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Location = new System.Drawing.Point(30, 90);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(65, 16);
            this.lblGioiTinh.TabIndex = 4;
            this.lblGioiTinh.Text = "Giới tính *:";
            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "Nữ",
            "Nam"});
            this.cboGioiTinh.Location = new System.Drawing.Point(150, 87);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(150, 24);
            this.cboGioiTinh.TabIndex = 5;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(30, 125);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(78, 16);
            this.lblTrangThai.TabIndex = 6;
            this.lblTrangThai.Text = "Trạng thái *:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Đang công tác",
            "Nghỉ việc",
            "Tạm nghỉ"});
            this.cboTrangThai.Location = new System.Drawing.Point(150, 122);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(150, 24);
            this.cboTrangThai.TabIndex = 7;
            // 
            // lblLoaiNV
            // 
            this.lblLoaiNV.AutoSize = true;
            this.lblLoaiNV.Location = new System.Drawing.Point(30, 160);
            this.lblLoaiNV.Name = "lblLoaiNV";
            this.lblLoaiNV.Size = new System.Drawing.Size(95, 16);
            this.lblLoaiNV.TabIndex = 8;
            this.lblLoaiNV.Text = "Loại nhân viên:";
            // 
            // txtLoaiNV
            // 
            this.txtLoaiNV.Location = new System.Drawing.Point(150, 157);
            this.txtLoaiNV.Name = "txtLoaiNV";
            this.txtLoaiNV.Size = new System.Drawing.Size(200, 22);
            this.txtLoaiNV.TabIndex = 9;
            // 
            // chkLaTuyenMoi
            // 
            this.chkLaTuyenMoi.AutoSize = true;
            this.chkLaTuyenMoi.Location = new System.Drawing.Point(150, 190);
            this.chkLaTuyenMoi.Name = "chkLaTuyenMoi";
            this.chkLaTuyenMoi.Size = new System.Drawing.Size(102, 20);
            this.chkLaTuyenMoi.TabIndex = 10;
            this.chkLaTuyenMoi.Text = "Là tuyển mới";
            this.chkLaTuyenMoi.UseVisualStyleBackColor = true;
            // 
            // lblCMND
            // 
            this.lblCMND.AutoSize = true;
            this.lblCMND.Location = new System.Drawing.Point(30, 225);
            this.lblCMND.Name = "lblCMND";
            this.lblCMND.Size = new System.Drawing.Size(90, 16);
            this.lblCMND.TabIndex = 11;
            this.lblCMND.Text = "CMND/CCCD:";
            // 
            // txtCMND
            // 
            this.txtCMND.Location = new System.Drawing.Point(150, 222);
            this.txtCMND.Name = "txtCMND";
            this.txtCMND.Size = new System.Drawing.Size(200, 22);
            this.txtCMND.TabIndex = 12;
            // 
            // lblSoDinhDanh
            // 
            this.lblSoDinhDanh.AutoSize = true;
            this.lblSoDinhDanh.Location = new System.Drawing.Point(30, 260);
            this.lblSoDinhDanh.Name = "lblSoDinhDanh";
            this.lblSoDinhDanh.Size = new System.Drawing.Size(103, 16);
            this.lblSoDinhDanh.TabIndex = 13;
            this.lblSoDinhDanh.Text = "Số định danh cá nhân:";
            // 
            // txtSoDinhDanh
            // 
            this.txtSoDinhDanh.Location = new System.Drawing.Point(150, 257);
            this.txtSoDinhDanh.Name = "txtSoDinhDanh";
            this.txtSoDinhDanh.Size = new System.Drawing.Size(200, 22);
            this.txtSoDinhDanh.TabIndex = 14;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(30, 295);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(46, 16);
            this.lblEmail.TabIndex = 15;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(150, 292);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 22);
            this.txtEmail.TabIndex = 16;
            // 
            // lblDienThoai
            // 
            this.lblDienThoai.AutoSize = true;
            this.lblDienThoai.Location = new System.Drawing.Point(30, 330);
            this.lblDienThoai.Name = "lblDienThoai";
            this.lblDienThoai.Size = new System.Drawing.Size(70, 16);
            this.lblDienThoai.TabIndex = 17;
            this.lblDienThoai.Text = "Điện thoại:";
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Location = new System.Drawing.Point(150, 327);
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new System.Drawing.Size(200, 22);
            this.txtDienThoai.TabIndex = 18;
            // 
            // lblDanToc
            // 
            this.lblDanToc.AutoSize = true;
            this.lblDanToc.Location = new System.Drawing.Point(30, 365);
            this.lblDanToc.Name = "lblDanToc";
            this.lblDanToc.Size = new System.Drawing.Size(56, 16);
            this.lblDanToc.TabIndex = 19;
            this.lblDanToc.Text = "Dân tộc:";
            // 
            // txtDanToc
            // 
            this.txtDanToc.Location = new System.Drawing.Point(150, 362);
            this.txtDanToc.Name = "txtDanToc";
            this.txtDanToc.Size = new System.Drawing.Size(150, 22);
            this.txtDanToc.TabIndex = 20;
            // 
            // lblTonGiao
            // 
            this.lblTonGiao.AutoSize = true;
            this.lblTonGiao.Location = new System.Drawing.Point(30, 400);
            this.lblTonGiao.Name = "lblTonGiao";
            this.lblTonGiao.Size = new System.Drawing.Size(59, 16);
            this.lblTonGiao.TabIndex = 21;
            this.lblTonGiao.Text = "Tôn giáo:";
            // 
            // txtTonGiao
            // 
            this.txtTonGiao.Location = new System.Drawing.Point(150, 397);
            this.txtTonGiao.Name = "txtTonGiao";
            this.txtTonGiao.Size = new System.Drawing.Size(150, 22);
            this.txtTonGiao.TabIndex = 22;
            // 
            // chkDoanVien
            // 
            this.chkDoanVien.AutoSize = true;
            this.chkDoanVien.Location = new System.Drawing.Point(150, 430);
            this.chkDoanVien.Name = "chkDoanVien";
            this.chkDoanVien.Size = new System.Drawing.Size(87, 20);
            this.chkDoanVien.TabIndex = 23;
            this.chkDoanVien.Text = "Đoàn viên";
            this.chkDoanVien.UseVisualStyleBackColor = true;
            // 
            // chkDangVien
            // 
            this.chkDangVien.AutoSize = true;
            this.chkDangVien.Location = new System.Drawing.Point(260, 430);
            this.chkDangVien.Name = "chkDangVien";
            this.chkDangVien.Size = new System.Drawing.Size(89, 20);
            this.chkDangVien.TabIndex = 24;
            this.chkDangVien.Text = "Đảng viên";
            this.chkDangVien.UseVisualStyleBackColor = true;
            // 
            // lblBHXH
            // 
            this.lblBHXH.AutoSize = true;
            this.lblBHXH.Location = new System.Drawing.Point(30, 465);
            this.lblBHXH.Name = "lblBHXH";
            this.lblBHXH.Size = new System.Drawing.Size(88, 16);
            this.lblBHXH.TabIndex = 25;
            this.lblBHXH.Text = "Sổ số BHXH:";
            // 
            // txtBHXH
            // 
            this.txtBHXH.Location = new System.Drawing.Point(150, 462);
            this.txtBHXH.Name = "txtBHXH";
            this.txtBHXH.Size = new System.Drawing.Size(200, 22);
            this.txtBHXH.TabIndex = 26;
            // 
            // lblNoiThuongTru
            // 
            this.lblNoiThuongTru.AutoSize = true;
            this.lblNoiThuongTru.Location = new System.Drawing.Point(30, 500);
            this.lblNoiThuongTru.Name = "lblNoiThuongTru";
            this.lblNoiThuongTru.Size = new System.Drawing.Size(97, 16);
            this.lblNoiThuongTru.TabIndex = 27;
            this.lblNoiThuongTru.Text = "Nơi thường trú:";
            // 
            // txtNoiThuongTru
            // 
            this.txtNoiThuongTru.Location = new System.Drawing.Point(150, 497);
            this.txtNoiThuongTru.Name = "txtNoiThuongTru";
            this.txtNoiThuongTru.Size = new System.Drawing.Size(300, 22);
            this.txtNoiThuongTru.TabIndex = 28;
            // 
            // lblQueQuan
            // 
            this.lblQueQuan.AutoSize = true;
            this.lblQueQuan.Location = new System.Drawing.Point(30, 535);
            this.lblQueQuan.Name = "lblQueQuan";
            this.lblQueQuan.Size = new System.Drawing.Size(65, 16);
            this.lblQueQuan.TabIndex = 29;
            this.lblQueQuan.Text = "Quê quán:";
            // 
            // txtQueQuan
            // 
            this.txtQueQuan.Location = new System.Drawing.Point(150, 532);
            this.txtQueQuan.Name = "txtQueQuan";
            this.txtQueQuan.Size = new System.Drawing.Size(300, 22);
            this.txtQueQuan.TabIndex = 30;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(150, 570);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 30);
            this.btnLuu.TabIndex = 31;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(270, 570);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 30);
            this.btnHuy.TabIndex = 32;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += (s, e) => this.Close();
            // 
            // FrmGiaoVienEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 620);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.txtQueQuan);
            this.Controls.Add(this.lblQueQuan);
            this.Controls.Add(this.txtNoiThuongTru);
            this.Controls.Add(this.lblNoiThuongTru);
            this.Controls.Add(this.txtBHXH);
            this.Controls.Add(this.lblBHXH);
            this.Controls.Add(this.chkDangVien);
            this.Controls.Add(this.chkDoanVien);
            this.Controls.Add(this.txtTonGiao);
            this.Controls.Add(this.lblTonGiao);
            this.Controls.Add(this.txtDanToc);
            this.Controls.Add(this.lblDanToc);
            this.Controls.Add(this.txtDienThoai);
            this.Controls.Add(this.lblDienThoai);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtSoDinhDanh);
            this.Controls.Add(this.lblSoDinhDanh);
            this.Controls.Add(this.txtCMND);
            this.Controls.Add(this.lblCMND);
            this.Controls.Add(this.chkLaTuyenMoi);
            this.Controls.Add(this.txtLoaiNV);
            this.Controls.Add(this.lblLoaiNV);
            this.Controls.Add(this.cboTrangThai);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.cboGioiTinh);
            this.Controls.Add(this.lblGioiTinh);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.lblNgaySinh);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.lblHoTen);
            this.Name = "FrmGiaoVienEdit";
            this.Text = "Thông tin giáo viên";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblLoaiNV;
        private System.Windows.Forms.TextBox txtLoaiNV;
        private System.Windows.Forms.CheckBox chkLaTuyenMoi;
        private System.Windows.Forms.Label lblCMND;
        private System.Windows.Forms.TextBox txtCMND;
        private System.Windows.Forms.Label lblSoDinhDanh;
        private System.Windows.Forms.TextBox txtSoDinhDanh;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDienThoai;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.Label lblDanToc;
        private System.Windows.Forms.TextBox txtDanToc;
        private System.Windows.Forms.Label lblTonGiao;
        private System.Windows.Forms.TextBox txtTonGiao;
        private System.Windows.Forms.CheckBox chkDoanVien;
        private System.Windows.Forms.CheckBox chkDangVien;
        private System.Windows.Forms.Label lblBHXH;
        private System.Windows.Forms.TextBox txtBHXH;
        private System.Windows.Forms.Label lblNoiThuongTru;
        private System.Windows.Forms.TextBox txtNoiThuongTru;
        private System.Windows.Forms.Label lblQueQuan;
        private System.Windows.Forms.TextBox txtQueQuan;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
