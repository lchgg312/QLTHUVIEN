using System;
using System.Windows.Forms;

namespace QLTVIEN
{
    public partial class FormDangNhap : System.Windows.Forms.Form
    {
        // ✅ Thuộc tính này giúp Form1 có thể lấy tên tài khoản sau khi đăng nhập
        public string TaiKhoan { get; private set; }

        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTaiKhoan.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            // 🔹 Giả lập kiểm tra tài khoản
            if (user == "admin" && pass == "123")
            {
                TaiKhoan = user; // ⚡ Gán tài khoản cho thuộc tính public
                DialogResult = DialogResult.OK; // Trả kết quả thành công cho Form cha (Form1)
                Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi đăng nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
