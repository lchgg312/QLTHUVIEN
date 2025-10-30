using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLTVIEN
{
    public partial class thống_kê : System.Windows.Forms.Form
    {
        public thống_kê()
        {
            InitializeComponent();

            // Đăng ký sự kiện Click cho nút "TẠO BÁO CÁO"
            this.btnTaoBaoCao.Click += new System.EventHandler(this.btnTaoBaoCao_Click);

            // Đăng ký sự kiện KeyDown cho Form để xử lý phím tắt
            this.KeyPreview = true; // Rất quan trọng để form nhận được sự kiện KeyDown
            this.KeyDown += new KeyEventHandler(thống_kê_KeyDown);

            // Đăng ký sự kiện Click cho các nút ToolStrip
            this.tsbRefresh.Click += new System.EventHandler(this.tsbRefresh_Click);
            this.tsbPrint.Click += new System.EventHandler(this.tsbPrint_Click);
            this.tsbExport.Click += new System.EventHandler(this.tsbExport_Click);
        }

        private void thống_kê_Load(object sender, EventArgs e)
        {
            // Thiết lập giá trị mặc định cho DatePicker
            dtpNgayBatDau.Value = DateTime.Now.AddMonths(-1); // Mặc định 1 tháng trước
            dtpNgayKetThuc.Value = DateTime.Now;

            // Thiết lập lựa chọn mặc định cho Combobox
            if (cbLoaiThongKe.Items.Count > 0)
            {
                cbLoaiThongKe.SelectedIndex = 0; // Chọn loại báo cáo đầu tiên
            }

            // Gán Placeholder ban đầu cho khu vực báo cáo
            SetReportPlaceholder("Vui lòng chọn Loại Báo Cáo và nhấn TẠO BÁO CÁO");
        }

        // --- Xử lý sự kiện chính ---

        private void btnTaoBaoCao_Click(object sender, EventArgs e)
        {
            TaoBaoCao();
        }

        private void tsbRefresh_Click(object sender, EventArgs e)
        {
            // Thực hiện lại việc tạo báo cáo với các tham số hiện tại
            TaoBaoCao();
        }

        private void thống_kê_KeyDown(object sender, KeyEventArgs e)
        {
            // Xử lý phím tắt F5 để tạo báo cáo
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true; // Ngăn chặn xử lý key mặc định
                TaoBaoCao();
            }
        }

        // --- Xử lý các chức năng phụ trợ ---

        private void tsbPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng In báo cáo được gọi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // THỰC TẾ: Gọi hàm Print() của ReportViewer
        }

        private void tsbExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Xuất file (PDF/Excel) được gọi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // THỰC TẾ: Gọi hàm Export() của ReportViewer
        }

        // --- Logic Xử lý Báo Cáo ---

        private void TaoBaoCao()
        {
            string loaiBaoCao = cbLoaiThongKe.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(loaiBaoCao))
            {
                MessageBox.Show("Vui lòng chọn một Loại Báo Cáo trước khi tạo.", "Lỗi Thiếu Tham Số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy các tham số lọc
            string maDoiTuong = txtMaDoiTuong.Text.Trim();
            DateTime ngayBatDau = dtpNgayBatDau.Value.Date;
            DateTime ngayKetThuc = dtpNgayKetThuc.Value.Date.AddDays(1).AddSeconds(-1); 

            SetReportPlaceholder("Đang tải dữ liệu cho báo cáo: " + loaiBaoCao + "...");
            string ketQuaSimulated = $"Báo cáo: {loaiBaoCao}\n" +
                                     $"Bộ lọc:\n" +
                                     $"- Mã: {(string.IsNullOrEmpty(maDoiTuong) ? "Tất cả" : maDoiTuong)}\n" +
                                     $"- Từ ngày: {ngayBatDau.ToShortDateString()}\n" +
                                     $"- Đến ngày: {ngayKetThuc.ToShortDateString()}\n\n" +
                                     "Dữ liệu báo cáo sẽ được hiển thị tại đây.";

            MessageBox.Show(ketQuaSimulated, "Tạo Báo Cáo Thành Công (Simulated)", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Cập nhật lại Placeholder (hoặc thay thế bằng ReportViewer)
            SetReportPlaceholder(ketQuaSimulated);
        }

        private void SetReportPlaceholder(string text)
        {
            // Đặt text cho Label placeholder để thông báo trạng thái
            lblPlaceholder.Text = text;
            lblPlaceholder.ForeColor = Color.DarkSlateGray;
            // Cần căn giữa lại Label nếu ReportViewer chưa được thêm vào
        }
    }
}