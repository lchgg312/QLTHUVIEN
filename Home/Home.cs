using System;
using System.Windows.Forms;

namespace QLTVIEN
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            // Gắn sự kiện nếu chưa gắn trong Designer
            this.Trangchu.Click += Trangchu_Click;
            this.Thongtin.Click += Thongtin_Click;
            this.Thoat.Click += BtnThoat_Click;
            
        }
        private void Thongtin_Click(object sender, EventArgs e)
        {
            try
            {
                // Xóa control cũ (nếu muốn chỉ hiện 1 trang)
                panelchinh.Controls.Clear();

                // Tạo instance UserControl TrangChu và thêm vào panel
                ThongTin trang = new ThongTin();
                trang.Dock = DockStyle.Fill;

                panelchinh.Controls.Add(trang);
                trang.BringToFront();   // đảm bảo hiển thị trên cùng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị ThongTin: " + ex.Message);
            }
        }
        private void BtnThoat_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes) Application.Exit();
        }
        private void Trangchu_Click(object sender, EventArgs e)
        {
            try
            {
                // Xóa control cũ (nếu muốn chỉ hiện 1 trang)
                panelchinh.Controls.Clear();

                // Tạo instance UserControl TrangChu và thêm vào panel
                TrangChu trang = new TrangChu();
                trang.Dock = DockStyle.Fill;

                panelchinh.Controls.Add(trang);
                trang.BringToFront();   // đảm bảo hiển thị trên cùng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị TrangChu: " + ex.Message);
            }
        }
    }
}
