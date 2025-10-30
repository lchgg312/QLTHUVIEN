namespace QLTVIEN
{
    partial class QLTV
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblTacGia;
        private System.Windows.Forms.Label lblTheLoai;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.TextBox txtTacGia;
        private System.Windows.Forms.ComboBox cmbTheLoai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.ComboBox cboLocTheLoai;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.DataGridView dgvSach;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuHeThong;
        private System.Windows.Forms.ToolStripMenuItem menuLuu;
        private System.Windows.Forms.ToolStripMenuItem menuTai;
        private System.Windows.Forms.ToolStripMenuItem menuThoat;
        private System.Windows.Forms.ToolStripMenuItem menuThongKe;
        private System.Windows.Forms.ToolStripMenuItem menuTroGiup;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblTacGia = new System.Windows.Forms.Label();
            this.lblTheLoai = new System.Windows.Forms.Label();
            this.txtMaSach = new System.Windows.Forms.TextBox();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.txtTacGia = new System.Windows.Forms.TextBox();
            this.cmbTheLoai = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.cboLocTheLoai = new System.Windows.Forms.ComboBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.dgvSach = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblQLTV = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tàiKhoảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngNhậpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngKýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLuu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTai = new System.Windows.Forms.ToolStripMenuItem();
            this.xuátDữLiệuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.tổngSốSáchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sốLượngTừngThểLoạiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.giớiThiệuPhầnMềmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hướngDẫnSửDụngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tácGiảToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kHOSÁCHToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xuấtThốngKêToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.bntTim = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMa.Location = new System.Drawing.Point(20, 39);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(85, 22);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã Sách:";
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTen.Location = new System.Drawing.Point(20, 76);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(93, 22);
            this.lblTen.TabIndex = 2;
            this.lblTen.Text = "Tên Sách:";
            // 
            // lblTacGia
            // 
            this.lblTacGia.AutoSize = true;
            this.lblTacGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTacGia.Location = new System.Drawing.Point(20, 114);
            this.lblTacGia.Name = "lblTacGia";
            this.lblTacGia.Size = new System.Drawing.Size(79, 22);
            this.lblTacGia.TabIndex = 4;
            this.lblTacGia.Text = "Tác Giả:";
            // 
            // lblTheLoai
            // 
            this.lblTheLoai.AutoSize = true;
            this.lblTheLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTheLoai.Location = new System.Drawing.Point(20, 152);
            this.lblTheLoai.Name = "lblTheLoai";
            this.lblTheLoai.Size = new System.Drawing.Size(86, 22);
            this.lblTheLoai.TabIndex = 6;
            this.lblTheLoai.Text = "Thể Loại:";
            // 
            // txtMaSach
            // 
            this.txtMaSach.Location = new System.Drawing.Point(90, 33);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.Size = new System.Drawing.Size(200, 33);
            this.txtMaSach.TabIndex = 1;
            // 
            // txtTenSach
            // 
            this.txtTenSach.Location = new System.Drawing.Point(90, 70);
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.Size = new System.Drawing.Size(200, 33);
            this.txtTenSach.TabIndex = 3;
            // 
            // txtTacGia
            // 
            this.txtTacGia.Location = new System.Drawing.Point(90, 108);
            this.txtTacGia.Name = "txtTacGia";
            this.txtTacGia.Size = new System.Drawing.Size(200, 33);
            this.txtTacGia.TabIndex = 5;
            // 
            // cmbTheLoai
            // 
            this.cmbTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTheLoai.FormattingEnabled = true;
            this.cmbTheLoai.Items.AddRange(new object[] {
            "Sách",
            "Truyện",
            "Tạp chí",
            "Khác"});
            this.cmbTheLoai.Location = new System.Drawing.Point(90, 149);
            this.cmbTheLoai.Name = "cmbTheLoai";
            this.cmbTheLoai.Size = new System.Drawing.Size(171, 30);
            this.cmbTheLoai.TabIndex = 7;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.Black;
            this.btnThem.Location = new System.Drawing.Point(23, 210);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 33);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.Coral;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(119, 210);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 33);
            this.btnXoa.TabIndex = 9;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.Turquoise;
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Location = new System.Drawing.Point(215, 210);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 33);
            this.btnSua.TabIndex = 10;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // cboLocTheLoai
            // 
            this.cboLocTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTheLoai.FormattingEnabled = true;
            this.cboLocTheLoai.Items.AddRange(new object[] {
            "Tất cả",
            "Sách",
            "Truyện",
            "Tạp chí",
            "Khác"});
            this.cboLocTheLoai.Location = new System.Drawing.Point(757, 106);
            this.cboLocTheLoai.Name = "cboLocTheLoai";
            this.cboLocTheLoai.Size = new System.Drawing.Size(139, 28);
            this.cboLocTheLoai.TabIndex = 12;
            this.cboLocTheLoai.SelectedIndexChanged += new System.EventHandler(this.cboLocTheLoai_SelectedIndexChanged);
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoc.Location = new System.Drawing.Point(690, 106);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(93, 25);
            this.lblLoc.TabIndex = 11;
            this.lblLoc.Text = "Lọc theo:";
            // 
            // dgvSach
            // 
            this.dgvSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSach.Location = new System.Drawing.Point(373, 132);
            this.dgvSach.Name = "dgvSach";
            this.dgvSach.RowHeadersWidth = 62;
            this.dgvSach.Size = new System.Drawing.Size(523, 332);
            this.dgvSach.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.lblMa);
            this.groupBox1.Controls.Add(this.txtMaSach);
            this.groupBox1.Controls.Add(this.lblTen);
            this.groupBox1.Controls.Add(this.btnSua);
            this.groupBox1.Controls.Add(this.txtTenSach);
            this.groupBox1.Controls.Add(this.btnXoa);
            this.groupBox1.Controls.Add(this.lblTacGia);
            this.groupBox1.Controls.Add(this.btnThem);
            this.groupBox1.Controls.Add(this.txtTacGia);
            this.groupBox1.Controls.Add(this.cmbTheLoai);
            this.groupBox1.Controls.Add(this.lblTheLoai);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(30, 132);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(319, 277);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông Tin Sách";
            // 
            // lblQLTV
            // 
            this.lblQLTV.AutoSize = true;
            this.lblQLTV.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQLTV.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblQLTV.Location = new System.Drawing.Point(175, 40);
            this.lblQLTV.Name = "lblQLTV";
            this.lblQLTV.Size = new System.Drawing.Size(561, 64);
            this.lblQLTV.TabIndex = 14;
            this.lblQLTV.Text = "QUẢN LÝ THƯ VIỆN";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Gainsboro;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tàiKhoảnToolStripMenuItem,
            this.menuHeThong,
            this.menuThongKe,
            this.menuTroGiup,
            this.kHOSÁCHToolStripMenuItem,
            this.xuấtThốngKêToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(908, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tàiKhoảnToolStripMenuItem
            // 
            this.tàiKhoảnToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đăngNhậpToolStripMenuItem,
            this.đăngXuấtToolStripMenuItem,
            this.đăngKýToolStripMenuItem});
            this.tàiKhoảnToolStripMenuItem.Name = "tàiKhoảnToolStripMenuItem";
            this.tàiKhoảnToolStripMenuItem.Size = new System.Drawing.Size(102, 29);
            this.tàiKhoảnToolStripMenuItem.Text = "Tài khoản";
            this.tàiKhoảnToolStripMenuItem.Click += new System.EventHandler(this.tàiKhoảnToolStripMenuItem_Click);
            // 
            // đăngNhậpToolStripMenuItem
            // 
            this.đăngNhậpToolStripMenuItem.Name = "đăngNhậpToolStripMenuItem";
            this.đăngNhậpToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.đăngNhậpToolStripMenuItem.Text = "Đăng nhập";
            this.đăngNhậpToolStripMenuItem.Click += new System.EventHandler(this.đăngNhậpToolStripMenuItem_Click);
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // đăngKýToolStripMenuItem
            // 
            this.đăngKýToolStripMenuItem.Name = "đăngKýToolStripMenuItem";
            this.đăngKýToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.đăngKýToolStripMenuItem.Text = "Đăng ký";
            this.đăngKýToolStripMenuItem.Click += new System.EventHandler(this.đăngKýToolStripMenuItem_Click);
            // 
            // menuHeThong
            // 
            this.menuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLuu,
            this.menuTai,
            this.xuátDữLiệuToolStripMenuItem,
            this.menuThoat});
            this.menuHeThong.Name = "menuHeThong";
            this.menuHeThong.Size = new System.Drawing.Size(103, 29);
            this.menuHeThong.Text = "Hệ thống";
            // 
            // menuLuu
            // 
            this.menuLuu.Name = "menuLuu";
            this.menuLuu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.menuLuu.Size = new System.Drawing.Size(311, 34);
            this.menuLuu.Text = "Lưu dữ liệu";
            // 
            // menuTai
            // 
            this.menuTai.Name = "menuTai";
            this.menuTai.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.menuTai.Size = new System.Drawing.Size(311, 34);
            this.menuTai.Text = "Tải dữ liệu";
            this.menuTai.Click += new System.EventHandler(this.menuTai_Click);
            // 
            // xuátDữLiệuToolStripMenuItem
            // 
            this.xuátDữLiệuToolStripMenuItem.Name = "xuátDữLiệuToolStripMenuItem";
            this.xuátDữLiệuToolStripMenuItem.Size = new System.Drawing.Size(311, 34);
            this.xuátDữLiệuToolStripMenuItem.Text = "Xuất dữ liệu";
            this.xuátDữLiệuToolStripMenuItem.Click += new System.EventHandler(this.xuátDữLiệuToolStripMenuItem_Click);
            // 
            // menuThoat
            // 
            this.menuThoat.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.menuThoat.Name = "menuThoat";
            this.menuThoat.Size = new System.Drawing.Size(311, 34);
            this.menuThoat.Text = "Thoát";
            // 
            // menuThongKe
            // 
            this.menuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tổngSốSáchToolStripMenuItem,
            this.sốLượngTừngThểLoạiToolStripMenuItem});
            this.menuThongKe.Name = "menuThongKe";
            this.menuThongKe.Size = new System.Drawing.Size(102, 29);
            this.menuThongKe.Text = "Thống kê";
            this.menuThongKe.Click += new System.EventHandler(this.menuThongKe_Click);
            // 
            // tổngSốSáchToolStripMenuItem
            // 
            this.tổngSốSáchToolStripMenuItem.Name = "tổngSốSáchToolStripMenuItem";
            this.tổngSốSáchToolStripMenuItem.Size = new System.Drawing.Size(293, 34);
            this.tổngSốSáchToolStripMenuItem.Text = "Tổng số sách";
            this.tổngSốSáchToolStripMenuItem.Click += new System.EventHandler(this.tổngSốSáchToolStripMenuItem_Click);
            // 
            // sốLượngTừngThểLoạiToolStripMenuItem
            // 
            this.sốLượngTừngThểLoạiToolStripMenuItem.Name = "sốLượngTừngThểLoạiToolStripMenuItem";
            this.sốLượngTừngThểLoạiToolStripMenuItem.Size = new System.Drawing.Size(293, 34);
            this.sốLượngTừngThểLoạiToolStripMenuItem.Text = "Số lượng từng thể loại";
            this.sốLượngTừngThểLoạiToolStripMenuItem.Click += new System.EventHandler(this.sốLượngTừngThểLoạiToolStripMenuItem_Click);
            // 
            // menuTroGiup
            // 
            this.menuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.giớiThiệuPhầnMềmToolStripMenuItem,
            this.hướngDẫnSửDụngToolStripMenuItem,
            this.tácGiảToolStripMenuItem});
            this.menuTroGiup.ForeColor = System.Drawing.SystemColors.ControlText;
            this.menuTroGiup.Name = "menuTroGiup";
            this.menuTroGiup.Size = new System.Drawing.Size(93, 29);
            this.menuTroGiup.Text = "Trợ giúp";
            // 
            // giớiThiệuPhầnMềmToolStripMenuItem
            // 
            this.giớiThiệuPhầnMềmToolStripMenuItem.Name = "giớiThiệuPhầnMềmToolStripMenuItem";
            this.giớiThiệuPhầnMềmToolStripMenuItem.Size = new System.Drawing.Size(280, 34);
            this.giớiThiệuPhầnMềmToolStripMenuItem.Text = "Giới thiệu phần mềm";
            // 
            // hướngDẫnSửDụngToolStripMenuItem
            // 
            this.hướngDẫnSửDụngToolStripMenuItem.Name = "hướngDẫnSửDụngToolStripMenuItem";
            this.hướngDẫnSửDụngToolStripMenuItem.Size = new System.Drawing.Size(280, 34);
            this.hướngDẫnSửDụngToolStripMenuItem.Text = "Hướng dẫn sử dụng";
            // 
            // tácGiảToolStripMenuItem
            // 
            this.tácGiảToolStripMenuItem.Name = "tácGiảToolStripMenuItem";
            this.tácGiảToolStripMenuItem.Size = new System.Drawing.Size(280, 34);
            this.tácGiảToolStripMenuItem.Text = "Tác giả";
            // 
            // kHOSÁCHToolStripMenuItem
            // 
            this.kHOSÁCHToolStripMenuItem.Name = "kHOSÁCHToolStripMenuItem";
            this.kHOSÁCHToolStripMenuItem.Size = new System.Drawing.Size(101, 29);
            this.kHOSÁCHToolStripMenuItem.Text = "Kho Sách";
            this.kHOSÁCHToolStripMenuItem.Click += new System.EventHandler(this.kHOSÁCHToolStripMenuItem_Click);
            // 
            // xuấtThốngKêToolStripMenuItem
            // 
            this.xuấtThốngKêToolStripMenuItem.Name = "xuấtThốngKêToolStripMenuItem";
            this.xuấtThốngKêToolStripMenuItem.Size = new System.Drawing.Size(144, 29);
            this.xuấtThốngKêToolStripMenuItem.Text = "Xuất Thống Kê";
            this.xuấtThốngKêToolStripMenuItem.Click += new System.EventHandler(this.xuấtThốngKêToolStripMenuItem_Click);
            // 
            // txtTim
            // 
            this.txtTim.BackColor = System.Drawing.SystemColors.Window;
            this.txtTim.Location = new System.Drawing.Point(454, 107);
            this.txtTim.Name = "txtTim";
            this.txtTim.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTim.Size = new System.Drawing.Size(174, 26);
            this.txtTim.TabIndex = 16;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            // 
            // bntTim
            // 
            this.bntTim.AutoEllipsis = true;
            this.bntTim.Location = new System.Drawing.Point(373, 104);
            this.bntTim.Name = "bntTim";
            this.bntTim.Size = new System.Drawing.Size(75, 23);
            this.bntTim.TabIndex = 17;
            this.bntTim.Text = "Tìm kiếm";
            this.bntTim.UseVisualStyleBackColor = true;
            this.bntTim.Click += new System.EventHandler(this.bntTim_Click);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(908, 490);
            this.Controls.Add(this.bntTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lblQLTV);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cboLocTheLoai);
            this.Controls.Add(this.dgvSach);
            this.Controls.Add(this.lblLoc);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Quản Lý Thư Viện";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblQLTV;
        private System.Windows.Forms.ToolStripMenuItem tổngSốSáchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sốLượngTừngThểLoạiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem giớiThiệuPhầnMềmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hướngDẫnSửDụngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tácGiảToolStripMenuItem;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.ToolStripMenuItem xuátDữLiệuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tàiKhoảnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngNhậpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.Button bntTim;
        private System.Windows.Forms.ToolStripMenuItem đăngKýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kHOSÁCHToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xuấtThốngKêToolStripMenuItem;
    }
}