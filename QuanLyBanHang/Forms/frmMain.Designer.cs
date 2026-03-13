namespace QuanLyBanHang.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuBCTK = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblChuaDangNhap = new ToolStripStatusLabel();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuLoaiSP = new ToolStripMenuItem();
            mnuHangSX = new ToolStripMenuItem();
            mnuSP = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNV = new ToolStripMenuItem();
            mnuHoaDon = new ToolStripMenuItem();
           
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuHuongDan = new ToolStripMenuItem();
            mnuThongTin = new ToolStripMenuItem();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            toolStripStatusLabel6 = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBCTK, mnuTroGiup });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(106, 29);
            mnuHeThong.Text = "Hệ Thống";
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiSP, mnuHangSX, mnuSP, mnuKhachHang, mnuNV, mnuHoaDon });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(89, 29);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuBCTK
            // 
          
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDan, mnuThongTin });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(93, 29);
            mnuTroGiup.Text = "Trợ giúp";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblChuaDangNhap, toolStripStatusLabel2, toolStripStatusLabel5, toolStripStatusLabel6, lblLienKet });
            statusStrip1.Location = new Point(0, 418);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 32);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblChuaDangNhap
            // 
            lblChuaDangNhap.Name = "lblChuaDangNhap";
            lblChuaDangNhap.Size = new Size(144, 25);
            lblChuaDangNhap.Text = "Chưa đăng nhập";
            lblChuaDangNhap.Click += toolStripStatusLabel1_Click;
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(270, 34);
            mnuDangNhap.Text = "Đăng nhập";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(270, 34);
            mnuDangXuat.Text = "Đăng xuất";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(270, 34);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(270, 34);
            mnuThoat.Text = "Thoát";
            // 
            // mnuLoaiSP
            // 
            mnuLoaiSP.Name = "mnuLoaiSP";
            mnuLoaiSP.Size = new Size(270, 34);
            mnuLoaiSP.Text = "Loại Sản Phẩm";
            // 
            // mnuHangSX
            // 
            mnuHangSX.Name = "mnuHangSX";
            mnuHangSX.Size = new Size(270, 34);
            mnuHangSX.Text = "Hãng Sản Xuất";
            // 
            // mnuSP
            // 
            mnuSP.Name = "mnuSP";
            mnuSP.Size = new Size(270, 34);
            mnuSP.Text = "Sản Phẩm";
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(270, 34);
            mnuKhachHang.Text = "Khách Hàng";
            // 
            // mnuNV
            // 
            mnuNV.Name = "mnuNV";
            mnuNV.Size = new Size(270, 34);
            mnuNV.Text = "Nhân Viên";
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(270, 34);
            mnuHoaDon.Text = "Hóa Đơn Bán Hàng";
            // 
            // mnuThongKeSanPham
            // 
         
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(275, 34);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            mnuThongKeDoanhThu.Click += thốngKêDoanhToolStripMenuItem_Click;
            // 
            // mnuHuongDan
            // 
            mnuHuongDan.Name = "mnuHuongDan";
            mnuHuongDan.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDan.Size = new Size(346, 34);
            mnuHuongDan.Text = "Hướng dẫn sử dụng";
            // 
            // mnuThongTin
            // 
            mnuThongTin.Name = "mnuThongTin";
            mnuThongTin.Size = new Size(346, 34);
            mnuThongTin.Text = "Thông tin phần mềm";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(0, 25);
            toolStripStatusLabel2.Click += toolStripStatusLabel2_Click;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(106, 25);
            lblLienKet.Text = "© 2024 FIT ";
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(0, 25);
            // 
            // toolStripStatusLabel6
            // 
            toolStripStatusLabel6.Name = "toolStripStatusLabel6";
            toolStripStatusLabel6.Size = new Size(535, 25);
            toolStripStatusLabel6.Spring = true;
            toolStripStatusLabel6.Text = "                                                                                                      ";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuBCTK;
        private ToolStripMenuItem thốngKêToolStripMenuItem;
        private ToolStripMenuItem mnuTroGiup;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblChuaDangNhap;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuLoaiSP;
        private ToolStripMenuItem mnuHangSX;
        private ToolStripMenuItem mnuSP;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNV;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem thốngKêSảnPhẩmToolStripMenuItem;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuHuongDan;
        private ToolStripMenuItem mnuThongTin;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel5;
        private ToolStripStatusLabel toolStripStatusLabel6;
        private ToolStripStatusLabel lblLienKet;
    }
}