using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLTVIEN
{
    public partial class khosach : System.Windows.Forms.Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=ADMIN\SQLEXPRESS;Initial Catalog=QLTHUVIEN;Integrated Security=True;TrustServerCertificate=True");

        public khosach()
        {
            InitializeComponent();
        }

        private void khosach_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            try
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Sach", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSach.DataSource = dt;
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaSach.Text = dgvSach.Rows[i].Cells["MaSach"].Value.ToString();
                txtTenSach.Text = dgvSach.Rows[i].Cells["TenSach"].Value.ToString();
                txtTacGia.Text = dgvSach.Rows[i].Cells["TacGia"].Value.ToString();
                txtSoLuong.Text = dgvSach.Rows[i].Cells["SoLuong"].Value.ToString();
                txtGiaBan.Text = dgvSach.Rows[i].Cells["GiaBan"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔹 Dùng lại đúng kết nối QLTHUVIEN
                conn.Open();

                // 🔹 Thêm đầy đủ cột (MaTheLoai)
                string sql = "INSERT INTO SACH (MaSach, TenSach, TacGia, MaTheLoai, SoLuong, GiaBan) " +
                             "VALUES (@MaSach, @TenSach, @TacGia, @MaTheLoai, @SoLuong, @GiaBan)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text);
                cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text);
                cmd.Parameters.AddWithValue("@MaTheLoai", txtMaSach.Text); // <-- thêm dòng này
                cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuong.Text));
                cmd.Parameters.AddWithValue("@GiaBan", decimal.Parse(txtGiaBan.Text));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm sách thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
                LoadData();
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string sql = "UPDATE Sach SET TenSach=@TenSach, TacGia=@TacGia, SoLuong=@SoLuong, GiaBan=@GiaBan WHERE MaSach=@MaSach";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text);
                cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text);
                cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuong.Text));
                cmd.Parameters.AddWithValue("@GiaBan", decimal.Parse(txtGiaBan.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật sách thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
                LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    string sql = "DELETE FROM Sach WHERE MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xóa sách thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                    LoadData();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMaSach_TextChanged(object sender, EventArgs e) { }
        private void txtTenSach_TextChanged(object sender, EventArgs e) { }
        private void txtTacGia_TextChanged(object sender, EventArgs e) { }
        private void txtSoLuong_TextChanged(object sender, EventArgs e) { }
        private void txtGiaBan_TextChanged(object sender, EventArgs e) { }

    }
}
