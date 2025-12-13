using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySach
{
    public partial class FormPhieuNhap : Form
    {
        DataProvider dtBase = new DataProvider();

        public FormPhieuNhap()
        {
            InitializeComponent();
        }

        private void FormPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDanhSachPhieu();
        }

        // 1. Load danh sách phiếu nhập (Master)
        void LoadDanhSachPhieu()
        {
            // JOIN để lấy tên nhà cung cấp thay vì mã
            string sql = @"
                SELECT pn.ma_phieu_nhap, pn.ngay_lap_phieu_nhap, ncc.ten_nha_cung_cap 
                FROM tbl_phieu_nhap pn 
                JOIN tbl_nha_cung_cap ncc ON pn.ma_nha_cung_cap = ncc.ma_nha_cung_cap
                ORDER BY pn.ngay_lap_phieu_nhap DESC"; // Phiếu mới nhất lên đầu

            dgvPhieuNhap.DataSource = dtBase.ExecuteQuery(sql);

            // Đặt tên cột tiếng Việt
            dgvPhieuNhap.Columns[0].HeaderText = "Mã Phiếu";
            dgvPhieuNhap.Columns[1].HeaderText = "Ngày Nhập";
            dgvPhieuNhap.Columns[2].HeaderText = "Nhà Cung Cấp";

            // Format cột ngày tháng
            dgvPhieuNhap.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        // 2. Sự kiện khi Click vào 1 phiếu nhập -> Load chi tiết (Detail)
        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy mã phiếu nhập của dòng được chọn
                string maPhieu = dgvPhieuNhap.Rows[e.RowIndex].Cells[0].Value.ToString();

                // Load chi tiết của phiếu đó
                LoadChiTietPhieu(maPhieu);
            }
        }

        void LoadChiTietPhieu(string maPhieu)
        {
            // JOIN để lấy tên sách và tính Thành tiền
            string sql = @"
                SELECT s.ma_sach, s.ten_sach, ct.so_luong, ct.don_gia_nhap, (ct.so_luong * ct.don_gia_nhap) AS thanh_tien
                FROM tbl_chi_tiet_phieu_nhap ct
                JOIN tbl_sach s ON ct.ma_sach = s.ma_sach
                WHERE ct.ma_phieu_nhap = " + maPhieu;

            dgvChiTiet.DataSource = dtBase.ExecuteQuery(sql);

            dgvChiTiet.Columns[0].HeaderText = "Mã Sách";
            dgvChiTiet.Columns[1].HeaderText = "Tên Sách";
            dgvChiTiet.Columns[2].HeaderText = "Số Lượng";
            dgvChiTiet.Columns[3].HeaderText = "Giá Nhập";
            dgvChiTiet.Columns[4].HeaderText = "Thành Tiền";

            // Format cột tiền tệ (thêm dấu phẩy ngăn cách hàng nghìn)
            dgvChiTiet.Columns[3].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns[4].DefaultCellStyle.Format = "N0";
        }

        // 3. Nút Tạo Phiếu Mới -> Mở FormNhapKho (Form nhập liệu ở bài trước)
        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            // Mở form nhập kho dưới dạng Dialog (Cửa sổ con)
            FormNhapKho frm = new FormNhapKho();
            frm.ShowDialog();

            // Sau khi nhập xong và tắt form nhập kho đi, ta load lại danh sách để thấy phiếu mới
            LoadDanhSachPhieu();
        }
    }
}
