namespace QLTVIEN
{
    partial class thống_kê
    {
        // ... (các phần khác giữ nguyên)

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.toolStripReportActions = new System.Windows.Forms.ToolStrip();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPrint = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.dtpNgayKetThuc = new System.Windows.Forms.DateTimePicker();
            this.lblNgayKetThuc = new System.Windows.Forms.Label();
            this.dtpNgayBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblNgayBatDau = new System.Windows.Forms.Label();
            this.txtMaDoiTuong = new System.Windows.Forms.TextBox();
            this.lblMaDoiTuong = new System.Windows.Forms.Label();
            this.btnTaoBaoCao = new System.Windows.Forms.Button();
            this.cbLoaiThongKe = new System.Windows.Forms.ComboBox();
            this.lblLoaiThongKe = new System.Windows.Forms.Label();
            this.panelReportContainer = new System.Windows.Forms.Panel();
            this.lblPlaceholder = new System.Windows.Forms.Label();
            this.toolStripReportActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.groupBoxFilters.SuspendLayout();
            this.panelReportContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripReportActions
            // 
            this.toolStripReportActions.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStripReportActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefresh,
            this.toolStripSeparator1,
            this.tsbPrint,
            this.tsbExport});
            this.toolStripReportActions.Location = new System.Drawing.Point(0, 0);
            this.toolStripReportActions.Name = "toolStripReportActions";
            this.toolStripReportActions.Size = new System.Drawing.Size(800, 25);
            this.toolStripReportActions.TabIndex = 0;
            this.toolStripReportActions.Text = "Thanh công cụ báo cáo";
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(34, 20);
            this.tsbRefresh.Text = "Tải lại (Refresh)";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbPrint
            // 
            this.tsbPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPrint.Name = "tsbPrint";
            this.tsbPrint.Size = new System.Drawing.Size(34, 20);
            this.tsbPrint.Text = "In Báo Cáo";
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Size = new System.Drawing.Size(34, 20);
            this.tsbExport.Text = "Xuất file (PDF/Excel)";
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 25);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.panelFilter);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.panelReportContainer);
            this.splitContainerMain.Size = new System.Drawing.Size(800, 425);
            this.splitContainerMain.SplitterDistance = 250;
            this.splitContainerMain.TabIndex = 1;
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panelFilter.Controls.Add(this.groupBoxFilters);
            this.panelFilter.Controls.Add(this.btnTaoBaoCao);
            this.panelFilter.Controls.Add(this.cbLoaiThongKe);
            this.panelFilter.Controls.Add(this.lblLoaiThongKe);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(5);
            this.panelFilter.Size = new System.Drawing.Size(250, 425);
            this.panelFilter.TabIndex = 0;
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilters.Controls.Add(this.dtpNgayKetThuc);
            this.groupBoxFilters.Controls.Add(this.lblNgayKetThuc);
            this.groupBoxFilters.Controls.Add(this.dtpNgayBatDau);
            this.groupBoxFilters.Controls.Add(this.lblNgayBatDau);
            this.groupBoxFilters.Controls.Add(this.txtMaDoiTuong);
            this.groupBoxFilters.Controls.Add(this.lblMaDoiTuong);
            this.groupBoxFilters.Location = new System.Drawing.Point(8, 77);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(234, 150);
            this.groupBoxFilters.TabIndex = 3;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Tham số lọc chi tiết";
            // 
            // dtpNgayKetThuc
            // 
            this.dtpNgayKetThuc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayKetThuc.Location = new System.Drawing.Point(100, 110);
            this.dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            this.dtpNgayKetThuc.Size = new System.Drawing.Size(128, 29);
            this.dtpNgayKetThuc.TabIndex = 5;
            // 
            // lblNgayKetThuc
            // 
            this.lblNgayKetThuc.AutoSize = true;
            this.lblNgayKetThuc.Location = new System.Drawing.Point(6, 114);
            this.lblNgayKetThuc.Name = "lblNgayKetThuc";
            this.lblNgayKetThuc.Size = new System.Drawing.Size(121, 23);
            this.lblNgayKetThuc.TabIndex = 4;
            this.lblNgayKetThuc.Text = "Ngày kết thúc:";
            // 
            // dtpNgayBatDau
            // 
            this.dtpNgayBatDau.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayBatDau.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayBatDau.Location = new System.Drawing.Point(100, 70);
            this.dtpNgayBatDau.Name = "dtpNgayBatDau";
            this.dtpNgayBatDau.Size = new System.Drawing.Size(128, 29);
            this.dtpNgayBatDau.TabIndex = 3;
            // 
            // lblNgayBatDau
            // 
            this.lblNgayBatDau.AutoSize = true;
            this.lblNgayBatDau.Location = new System.Drawing.Point(6, 74);
            this.lblNgayBatDau.Name = "lblNgayBatDau";
            this.lblNgayBatDau.Size = new System.Drawing.Size(118, 23);
            this.lblNgayBatDau.TabIndex = 2;
            this.lblNgayBatDau.Text = "Ngày bắt đầu:";
            // 
            // txtMaDoiTuong
            // 
            this.txtMaDoiTuong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaDoiTuong.Location = new System.Drawing.Point(100, 30);
            this.txtMaDoiTuong.Name = "txtMaDoiTuong";
            this.txtMaDoiTuong.Size = new System.Drawing.Size(128, 29);
            this.txtMaDoiTuong.TabIndex = 1;
            // 
            // lblMaDoiTuong
            // 
            this.lblMaDoiTuong.AutoSize = true;
            this.lblMaDoiTuong.Location = new System.Drawing.Point(6, 33);
            this.lblMaDoiTuong.Name = "lblMaDoiTuong";
            this.lblMaDoiTuong.Size = new System.Drawing.Size(118, 23);
            this.lblMaDoiTuong.TabIndex = 0;
            this.lblMaDoiTuong.Text = "Mã đối tượng:";
            // 
            // btnTaoBaoCao
            // 
            this.btnTaoBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTaoBaoCao.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTaoBaoCao.FlatAppearance.BorderSize = 0;
            this.btnTaoBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnTaoBaoCao.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTaoBaoCao.Location = new System.Drawing.Point(8, 240);
            this.btnTaoBaoCao.Name = "btnTaoBaoCao";
            this.btnTaoBaoCao.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTaoBaoCao.Size = new System.Drawing.Size(234, 35);
            this.btnTaoBaoCao.TabIndex = 2;
            this.btnTaoBaoCao.Text = "TẠO BÁO CÁO (F5)";
            this.btnTaoBaoCao.UseVisualStyleBackColor = false;
            // 
            // cbLoaiThongKe
            // 
            this.cbLoaiThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbLoaiThongKe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLoaiThongKe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLoaiThongKe.FormattingEnabled = true;
            this.cbLoaiThongKe.Items.AddRange(new object[] {
            "Báo cáo Mượn trả",
            "Thống kê Độc giả quá hạn",
            "Báo cáo tình hình sách theo Thể loại",
            "Thống kê Sách mới nhập"});
            this.cbLoaiThongKe.Location = new System.Drawing.Point(8, 48);
            this.cbLoaiThongKe.Name = "cbLoaiThongKe";
            this.cbLoaiThongKe.Size = new System.Drawing.Size(234, 33);
            this.cbLoaiThongKe.TabIndex = 1;
            // 
            // lblLoaiThongKe
            // 
            this.lblLoaiThongKe.AutoSize = true;
            this.lblLoaiThongKe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiThongKe.Location = new System.Drawing.Point(3, 20);
            this.lblLoaiThongKe.Name = "lblLoaiThongKe";
            this.lblLoaiThongKe.Size = new System.Drawing.Size(154, 25);
            this.lblLoaiThongKe.TabIndex = 0;
            this.lblLoaiThongKe.Text = "Loại Báo Cáo (*):";
            // 
            // panelReportContainer
            // 
            this.panelReportContainer.BackColor = System.Drawing.Color.White;
            this.panelReportContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelReportContainer.Controls.Add(this.lblPlaceholder);
            this.panelReportContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReportContainer.Location = new System.Drawing.Point(0, 0);
            this.panelReportContainer.Name = "panelReportContainer";
            this.panelReportContainer.Size = new System.Drawing.Size(546, 425);
            this.panelReportContainer.TabIndex = 0;
            // 
            // lblPlaceholder
            // 
            this.lblPlaceholder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPlaceholder.AutoSize = true;
            this.lblPlaceholder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlaceholder.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblPlaceholder.Location = new System.Drawing.Point(170, 200);
            this.lblPlaceholder.Name = "lblPlaceholder";
            this.lblPlaceholder.Size = new System.Drawing.Size(409, 32);
            this.lblPlaceholder.TabIndex = 0;
            this.lblPlaceholder.Text = "NỘI DUNG BÁO CÁO (Report Viewer)";
            // 
            // thống_kê
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.toolStripReportActions);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "thống_kê";
            this.Text = "QUẢN LÝ BÁO CÁO & THỐNG KÊ THƯ VIỆN";
            this.Load += new System.EventHandler(this.thống_kê_Load);
            this.toolStripReportActions.ResumeLayout(false);
            this.toolStripReportActions.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            this.panelReportContainer.ResumeLayout(false);
            this.panelReportContainer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStripReportActions;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbPrint;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Panel panelReportContainer;
        private System.Windows.Forms.Label lblPlaceholder;
        private System.Windows.Forms.Button btnTaoBaoCao;
        private System.Windows.Forms.ComboBox cbLoaiThongKe;
        private System.Windows.Forms.Label lblLoaiThongKe;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.DateTimePicker dtpNgayKetThuc;
        private System.Windows.Forms.Label lblNgayKetThuc;
        private System.Windows.Forms.DateTimePicker dtpNgayBatDau;
        private System.Windows.Forms.Label lblNgayBatDau;
        private System.Windows.Forms.TextBox txtMaDoiTuong;
        private System.Windows.Forms.Label lblMaDoiTuong;
    }
}