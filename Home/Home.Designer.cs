using System;

namespace QLTVIEN
{
    partial class Home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Thoat = new Guna.UI2.WinForms.Guna2Button();
            this.Thongtin = new Guna.UI2.WinForms.Guna2Button();
            this.Trangchu = new Guna.UI2.WinForms.Guna2Button();
            this.panelchinh = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(3, 71);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(1001, 0);
            this.flowLayoutPanel2.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.flowLayoutPanel1.Controls.Add(this.pictureBox1);
            this.flowLayoutPanel1.Controls.Add(this.label1);
            this.flowLayoutPanel1.Controls.Add(this.flowLayoutPanel3);
            this.flowLayoutPanel1.Controls.Add(this.flowLayoutPanel2);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(980, 65);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(74, 56);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(83, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(493, 45);
            this.label1.TabIndex = 3;
            this.label1.Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.flowLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel3.Location = new System.Drawing.Point(3, 65);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(998, 0);
            this.flowLayoutPanel3.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.Thoat);
            this.panel1.Controls.Add(this.Thongtin);
            this.panel1.Controls.Add(this.Trangchu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 65);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(980, 60);
            this.panel1.TabIndex = 1;
            // 
            // Thoat
            // 
            this.Thoat.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.Thoat.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.Thoat.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.Thoat.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.Thoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Thoat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Thoat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Thoat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Thoat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Thoat.FillColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Thoat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Thoat.ForeColor = System.Drawing.Color.Black;
            this.Thoat.HoverState.CustomBorderColor = System.Drawing.Color.Yellow;
            this.Thoat.Location = new System.Drawing.Point(795, 0);
            this.Thoat.Name = "Thoat";
            this.Thoat.Size = new System.Drawing.Size(186, 60);
            this.Thoat.TabIndex = 3;
            this.Thoat.Text = "Thoát";
            // 
            // Thongtin
            // 
            this.Thongtin.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.Thongtin.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.Thongtin.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.Thongtin.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.Thongtin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Thongtin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Thongtin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Thongtin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Thongtin.FillColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Thongtin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Thongtin.ForeColor = System.Drawing.Color.Black;
            this.Thongtin.HoverState.CustomBorderColor = System.Drawing.Color.Yellow;
            this.Thongtin.Location = new System.Drawing.Point(599, 0);
            this.Thongtin.Name = "Thongtin";
            this.Thongtin.Size = new System.Drawing.Size(190, 60);
            this.Thongtin.TabIndex = 6;
            this.Thongtin.Text = "Thông Tin";
            this.Thongtin.Click += new System.EventHandler(this.guna2Button5_Click);
            // 
            // Trangchu
            // 
            this.Trangchu.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.Trangchu.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.Trangchu.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.Trangchu.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.Trangchu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Trangchu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Trangchu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Trangchu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Trangchu.FillColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Trangchu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Trangchu.ForeColor = System.Drawing.Color.Black;
            this.Trangchu.HoverState.CustomBorderColor = System.Drawing.Color.Yellow;
            this.Trangchu.Location = new System.Drawing.Point(1, 0);
            this.Trangchu.Name = "Trangchu";
            this.Trangchu.Size = new System.Drawing.Size(592, 60);
            this.Trangchu.TabIndex = 0;
            this.Trangchu.Text = "Trang chủ";
            // 
            // panelchinh
            // 
            this.panelchinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelchinh.Location = new System.Drawing.Point(0, 125);
            this.panelchinh.Name = "panelchinh";
            this.panelchinh.Size = new System.Drawing.Size(980, 553);
            this.panelchinh.TabIndex = 2;
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Thoat;
            this.ClientSize = new System.Drawing.Size(980, 678);
            this.Controls.Add(this.panelchinh);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Home";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Home";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
           
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button Trangchu;
        private Guna.UI2.WinForms.Guna2Button Thoat;
        private Guna.UI2.WinForms.Guna2Button Thongtin;
        private System.Windows.Forms.Panel panelchinh;
    }
}