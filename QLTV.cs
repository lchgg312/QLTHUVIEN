using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel; 
using System.Data.Entity;
using QLTVIEN.Models;
using System.Data.SqlClient;

namespace QLTVIEN
{
    public partial class QLTV : System.Windows.Forms.Form
    {
        // 🔹 Chuỗi kết nối (chỉnh lại nếu cần)
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=QLTHUVIEN;Integrated Security=True";

        public QLTV()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTheLoai();   // Đổ thể loại vào combobox nhập sách
            LoadSach();      // Hiển thị danh sách
            LoadLocTheLoai(); // Đổ thể loại vào combobox lọc
        }

        // 🔹 Load danh sách thể loại cho combobox thêm/sửa
        private void LoadTheLoai()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaTheLoai, TenTheLoai FROM THELOAI";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbTheLoai.DataSource = dt;
                cmbTheLoai.DisplayMember = "TenTheLoai";
                cmbTheLoai.ValueMember = "MaTheLoai";
            }
        }

        // 🔹 Load thể loại cho combobox lọc
        private void LoadLocTheLoai()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaTheLoai, TenTheLoai FROM THELOAI";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow row = dt.NewRow();
                row["MaTheLoai"] = DBNull.Value;
                row["TenTheLoai"] = "-- Tất cả --";
                dt.Rows.InsertAt(row, 0);

                cboLocTheLoai.DataSource = dt;
                cboLocTheLoai.DisplayMember = "TenTheLoai";
                cboLocTheLoai.ValueMember = "MaTheLoai";
            }
        }

        // 🔹 Load danh sách sách ra DataGridView
        private void LoadSach(string maTheLoai = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT S.MaSach, S.TenSach, S.TacGia, T.TenTheLoai
                               FROM SACH S
                               JOIN THELOAI T ON S.MaTheLoai = T.MaTheLoai";
                if (!string.IsNullOrEmpty(maTheLoai))
                    sql += " WHERE S.MaTheLoai = @MaTheLoai";

                SqlCommand cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(maTheLoai))
                    cmd.Parameters.AddWithValue("@MaTheLoai", maTheLoai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSach.DataSource = dt;
            }
        }

        // 🔹 Thêm sách
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "INSERT INTO SACH (MaSach, TenSach, TacGia, MaTheLoai) VALUES (@MaSach, @TenSach, @TacGia, @MaTheLoai)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                    cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text);
                    cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text);
                    cmd.Parameters.AddWithValue("@MaTheLoai", cmbTheLoai.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("✅ Thêm sách thành công!");
                LoadSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        // 🔹 Xóa sách
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sách này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "DELETE FROM SACH WHERE MaSach = @MaSach";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("🗑️ Xóa sách thành công!");
                LoadSach();
            }
        }

        // 🔹 Sửa thông tin sách
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "UPDATE SACH SET TenSach=@TenSach, TacGia=@TacGia, MaTheLoai=@MaTheLoai WHERE MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                    cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text);
                    cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text);
                    cmd.Parameters.AddWithValue("@MaTheLoai", cmbTheLoai.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✏️ Cập nhật thành công!");
                LoadSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        // 🔹 Khi click vào DataGridView → đổ dữ liệu lên TextBox
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaSach.Text = dgvSach.Rows[e.RowIndex].Cells["MaSach"].Value.ToString();
                txtTenSach.Text = dgvSach.Rows[e.RowIndex].Cells["TenSach"].Value.ToString();
                txtTacGia.Text = dgvSach.Rows[e.RowIndex].Cells["TacGia"].Value.ToString();
                cmbTheLoai.Text = dgvSach.Rows[e.RowIndex].Cells["TenTheLoai"].Value.ToString();
            }
        }

        // 🔹 Lọc theo thể loại
        private void cboLocTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLocTheLoai.SelectedValue == DBNull.Value)
                LoadSach();
            else
                LoadSach(cboLocTheLoai.SelectedValue.ToString());
        }

        private void bntTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTim.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT S.MaSach, S.TenSach, S.TacGia, T.TenTheLoai
                       FROM SACH S
                       JOIN THELOAI T ON S.MaTheLoai = T.MaTheLoai
                       WHERE S.TenSach LIKE @keyword OR S.TacGia LIKE @keyword";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSach.DataSource = dt;
            }
        }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            bntTim_Click(sender, e);
        }

        // 🔹 Xuất dữ liệu ra Excel
        private void xuátDữLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSach.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel File|*.xlsx";
                saveFileDialog.Title = "Chọn nơi lưu file Excel";
                saveFileDialog.FileName = "DanhSachSach.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        DataTable dt = new DataTable();

                        // Lấy dữ liệu từ DataGridView
                        foreach (DataGridViewColumn column in dgvSach.Columns)
                            dt.Columns.Add(column.HeaderText);

                        foreach (DataGridViewRow row in dgvSach.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                DataRow newRow = dt.NewRow();
                                for (int i = 0; i < dgvSach.Columns.Count; i++)
                                    newRow[i] = row.Cells[i].Value ?? "";
                                dt.Rows.Add(newRow);
                            }
                        }

                        workbook.Worksheets.Add(dt, "DanhSachSach");
                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("✅ Xuất dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message);
            }
        }

        private void menuTai_Click(object sender, EventArgs e)
        {
            try
            {
                LoadTheLoai();      // Nạp lại danh sách thể loại
                LoadSach();         // Nạp lại danh sách sách
                LoadLocTheLoai();   // Nạp lại combobox lọc

                MessageBox.Show("🔄 Dữ liệu đã được tải lại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuThongKe_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Đếm tổng số sách
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM SACH", conn);
                int tongSach = (int)cmd1.ExecuteScalar();

                // Đếm tổng số thể loại
                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM THELOAI", conn);
                int tongTheLoai = (int)cmd2.ExecuteScalar();

                MessageBox.Show($"📊 Tổng số sách: {tongSach}\n📚 Tổng số thể loại: {tongTheLoai}",
                                "Thống kê tổng quan",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void tổngSốSáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SACH", conn);
                int tongSach = (int)cmd.ExecuteScalar();

                MessageBox.Show($"📚 Tổng số sách hiện có: {tongSach}",
                                "Thống kê tổng số sách",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void sốLượngTừngThểLoạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT T.TenTheLoai AS [Thể loại], COUNT(S.MaSach) AS [Số lượng sách]
                       FROM THELOAI T
                       LEFT JOIN SACH S ON T.MaTheLoai = S.MaTheLoai
                       GROUP BY T.TenTheLoai";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSach.DataSource = dt; // Hiển thị kết quả thống kê ngay trên DataGridView
            }

            MessageBox.Show("✅ Đã hiển thị thống kê số lượng sách theo từng thể loại!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng quản lý tài khoản cho phép bạn đăng nhập, đăng xuất và thay đổi thông tin người dùng.",
                "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static bool IsLoggedIn = false; // Trạng thái đăng nhập
        private static string CurrentUser = ""; // Lưu tên tài khoản đăng nhập hiện tại

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IsLoggedIn)
            {
                MessageBox.Show($"Bạn đã đăng nhập với tài khoản: {CurrentUser}",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 🔹 Hiển thị form đăng nhập
            FormDangNhap frm = new FormDangNhap();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                IsLoggedIn = true;
                CurrentUser = frm.TaiKhoan; // Giả sử FormDangNhap có thuộc tính public string TaiKhoan
                MessageBox.Show($"Đăng nhập thành công! Xin chào {CurrentUser}.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại hoặc đã hủy.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsLoggedIn)
            {
                MessageBox.Show("Bạn chưa đăng nhập!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất không?",
                                                  "Xác nhận", MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                IsLoggedIn = false;
                MessageBox.Show("Đăng xuất thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                CurrentUser = "";
            }
        }

        private void đăngKýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDangKy f = new FormDangKy();
            f.ShowDialog();
        }

        private void kHOSÁCHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (System.Windows.Forms.Form f in Application.OpenForms)
            {
                if (f.GetType().Name == "KhoSach")
                {
                    f.Activate();
                    return;
                }
            }

            // Make sure KhoSach is defined somewhere in your project
            khosach frmKho = new khosach();
            frmKho.Show();
        }

        // Đặt đoạn code này vào file Form1.cs (nơi chứa các hàm xử lý sự kiện)

        private void xuấtThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Giả định tên Form thống kê/báo cáo của bạn là 'thống_kê' hoặc 'FormBaoCao'
            // Nếu bạn đặt tên form là 'thống_kê' (như trong các câu trả lời trước):
            try
            {
                // 1. Khởi tạo đối tượng Form thống kê/báo cáo
                thống_kê formThongKe = new thống_kê();

                // 2. Hiển thị Form thống kê
                // Dùng Show() để cho phép người dùng vẫn thao tác với Form chính (Form1)
                formThongKe.Show();

                // Nếu bạn muốn người dùng bắt buộc phải đóng Form thống kê trước khi quay lại Form chính, dùng ShowDialog()
                // formThongKe.ShowDialog();
            }
            catch (System.Exception ex)
            {
                // Xử lý lỗi nếu không tìm thấy Form 'thống_kê'
                MessageBox.Show("Không thể mở Form Thống kê. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
