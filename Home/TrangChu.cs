using System;
using System.Windows.Forms;

namespace QLTVIEN
{
    public partial class TrangChu : UserControl
    {
        public TrangChu()
        {
            InitializeComponent();

            // Gắn sự kiện (nếu Designer chưa gắn)
            this.Dangnhap.Click -= Dangnhap_Click; // an toàn: tránh gắn chồng
            this.Dangnhap.Click += Dangnhap_Click;

            this.Dangky.Click -= Dangky_Click;
            this.Dangky.Click += Dangky_Click;
        }

        private void Dangnhap_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở form đăng nhập (modal)
                FormDangNhap frm = new FormDangNhap();
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this.ParentForm); // modal so với cửa sổ cha
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở FormDangNhap: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dangky_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở form đăng ký (modal)
                FormDangKy frm = new FormDangKy();
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this.ParentForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở FormDangKy: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
