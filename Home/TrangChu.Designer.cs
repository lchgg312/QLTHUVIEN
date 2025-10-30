namespace QLTVIEN
{
    partial class TrangChu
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.Dangnhap = new Guna.UI2.WinForms.Guna2Button();
            this.Dangky = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.label4);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.Dangky);
            this.guna2Panel1.Controls.Add(this.Dangnhap);
            this.guna2Panel1.Location = new System.Drawing.Point(34, 23);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(407, 505);
            this.guna2Panel1.TabIndex = 0;
            // 
            // Dangnhap
            // 
            this.Dangnhap.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Dangnhap.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Dangnhap.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Dangnhap.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Dangnhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dangnhap.ForeColor = System.Drawing.Color.White;
            this.Dangnhap.Location = new System.Drawing.Point(32, 369);
            this.Dangnhap.Name = "Dangnhap";
            this.Dangnhap.Size = new System.Drawing.Size(171, 81);
            this.Dangnhap.TabIndex = 0;
            this.Dangnhap.Text = "Đăng nhập";
            // 
            // Dangky
            // 
            this.Dangky.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Dangky.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Dangky.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Dangky.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Dangky.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dangky.ForeColor = System.Drawing.Color.White;
            this.Dangky.Location = new System.Drawing.Point(209, 369);
            this.Dangky.Name = "Dangky";
            this.Dangky.Size = new System.Drawing.Size(171, 81);
            this.Dangky.TabIndex = 1;
            this.Dangky.Text = "Đăng ký";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(357, 113);
            this.label1.TabIndex = 5;
            this.label1.Text = "🏛️ Hệ thống Quản lý Thư viện";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(353, 194);
            this.label4.TabIndex = 7;
            this.label4.Text = "Ứng dụng hỗ trợ nhân viên thư viện quản lý sách, độc giả và mượn trả nhanh chóng." +
    "\nGiúp công việc tra cứu, thống kê và cập nhật dữ liệu trở nên dễ dàng, chính xác" +
    " và hiện đại hơn mỗi ngày.";
            // 
            // TrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QLTVIEN.Properties.Resources.thuvien;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.guna2Panel1);
            this.Name = "TrangChu";
            this.Size = new System.Drawing.Size(980, 553); 
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button Dangky;
        private Guna.UI2.WinForms.Guna2Button Dangnhap;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
    }
}
