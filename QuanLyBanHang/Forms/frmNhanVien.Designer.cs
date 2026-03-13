namespace QuanLyBanHang.Forms
{
    partial class frmNhanVien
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtHoTen = new TextBox();
            txtDT = new TextBox();
            txtDC = new TextBox();
            txtDN = new TextBox();
            txtMK = new TextBox();
            txtCV = new TextBox();
            btnXuat = new Button();
            btnThoat = new Button();
            btnNhap = new Button();
            btnXoa = new Button();
            btnTimKiem = new Button();
            btnHuy = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnThem = new Button();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            clmID = new DataGridViewTextBoxColumn();
            clmHoTen = new DataGridViewTextBoxColumn();
            clmDT = new DataGridViewTextBoxColumn();
            clmDC = new DataGridViewTextBoxColumn();
            clmDN = new DataGridViewTextBoxColumn();
            clmCV = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtCV);
            groupBox1.Controls.Add(txtMK);
            groupBox1.Controls.Add(txtDN);
            groupBox1.Controls.Add(txtDC);
            groupBox1.Controls.Add(txtDT);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(2, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1122, 226);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhân viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 66);
            label1.Name = "label1";
            label1.Size = new Size(117, 25);
            label1.TabIndex = 0;
            label1.Text = "Họ và Tên (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 113);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 1;
            label2.Text = "Điện thoại:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 162);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 2;
            label3.Text = "Địa chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(397, 66);
            label4.Name = "label4";
            label4.Size = new Size(156, 25);
            label4.TabIndex = 3;
            label4.Text = "Tên đăng nhập (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(440, 113);
            label5.Name = "label5";
            label5.Size = new Size(113, 25);
            label5.TabIndex = 4;
            label5.Text = "Mật khẩu (*):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(450, 162);
            label6.Name = "label6";
            label6.Size = new Size(103, 25);
            label6.TabIndex = 5;
            label6.Text = "Chức vụ (*):";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(144, 66);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(226, 31);
            txtHoTen.TabIndex = 6;
            // 
            // txtDT
            // 
            txtDT.Location = new Point(144, 113);
            txtDT.Name = "txtDT";
            txtDT.Size = new Size(226, 31);
            txtDT.TabIndex = 7;
            // 
            // txtDC
            // 
            txtDC.Location = new Point(144, 162);
            txtDC.Name = "txtDC";
            txtDC.Size = new Size(226, 31);
            txtDC.TabIndex = 8;
            // 
            // txtDN
            // 
            txtDN.Location = new Point(559, 63);
            txtDN.Name = "txtDN";
            txtDN.Size = new Size(183, 31);
            txtDN.TabIndex = 9;
            // 
            // txtMK
            // 
            txtMK.Location = new Point(559, 113);
            txtMK.Name = "txtMK";
            txtMK.Size = new Size(183, 31);
            txtMK.TabIndex = 10;
            // 
            // txtCV
            // 
            txtCV.Location = new Point(559, 159);
            txtCV.Name = "txtCV";
            txtCV.Size = new Size(183, 31);
            txtCV.TabIndex = 11;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(996, 142);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(112, 34);
            btnXuat.TabIndex = 19;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(878, 142);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 34);
            btnThoat.TabIndex = 20;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(996, 102);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(112, 34);
            btnNhap.TabIndex = 17;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(760, 142);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 14;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(996, 62);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(112, 34);
            btnTimKiem.TabIndex = 15;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(878, 102);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(112, 34);
            btnHuy.TabIndex = 18;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(760, 102);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 13;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(878, 62);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 34);
            btnLuu.TabIndex = 16;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(760, 62);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 12;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(2, 223);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1122, 427);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách nhân viên";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { clmID, clmHoTen, clmDT, clmDC, clmDN, clmCV });
            dataGridView1.Location = new Point(0, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1122, 397);
            dataGridView1.TabIndex = 0;
            // 
            // clmID
            // 
            clmID.HeaderText = "ID";
            clmID.MinimumWidth = 8;
            clmID.Name = "clmID";
            clmID.Width = 150;
            // 
            // clmHoTen
            // 
            clmHoTen.HeaderText = "Họ và tên";
            clmHoTen.MinimumWidth = 8;
            clmHoTen.Name = "clmHoTen";
            clmHoTen.Width = 150;
            // 
            // clmDT
            // 
            clmDT.HeaderText = "Điện thoại";
            clmDT.MinimumWidth = 8;
            clmDT.Name = "clmDT";
            clmDT.Width = 150;
            // 
            // clmDC
            // 
            clmDC.HeaderText = "Địa chỉ";
            clmDC.MinimumWidth = 8;
            clmDC.Name = "clmDC";
            clmDC.Width = 150;
            // 
            // clmDN
            // 
            clmDN.HeaderText = "Tên đăng nhập";
            clmDN.MinimumWidth = 8;
            clmDN.Name = "clmDN";
            clmDN.Width = 150;
            // 
            // clmCV
            // 
            clmCV.HeaderText = "Chức vụ";
            clmCV.MinimumWidth = 8;
            clmCV.Name = "clmCV";
            clmCV.Width = 150;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 662);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhanVien";
            Text = "frmNhanVien";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtCV;
        private TextBox txtMK;
        private TextBox txtDN;
        private TextBox txtDC;
        private TextBox txtDT;
        private TextBox txtHoTen;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnXuat;
        private Button btnThoat;
        private Button btnNhap;
        private Button btnXoa;
        private Button btnTimKiem;
        private Button btnHuy;
        private Button btnSua;
        private Button btnLuu;
        private Button btnThem;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn clmID;
        private DataGridViewTextBoxColumn clmHoTen;
        private DataGridViewTextBoxColumn clmDT;
        private DataGridViewTextBoxColumn clmDC;
        private DataGridViewTextBoxColumn clmDN;
        private DataGridViewTextBoxColumn clmCV;
    }
}