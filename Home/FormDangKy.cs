using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLTVIEN
{
    public partial class FormDangKy : System.Windows.Forms.Form
    {
        // ✅ Kết nối SQL Server
        string connectionString = @"Data Source=ADMIN\SQLEXPRESS;Initial Catalog=QLTHUVIEN;Integrated Security=True";

        public FormDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // ✅ Kiểm tra input
            if (string.IsNullOrWhiteSpace(txtUser.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirm.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (txtPass.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            // ✅ Lưu vào SQL
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string sql = "INSERT INTO TAIKHOAN (TenDN, MatKhau) VALUES (@User, @Pass)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@User", txtUser.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pass", txtPass.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đăng ký thành công!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
