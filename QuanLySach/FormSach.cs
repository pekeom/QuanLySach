using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel; // Đặt tên ngắn gọn là Excel

namespace QuanLySach
{
    public partial class FormSach : Form
    {
        // Gọi class DataProvider dùng chung
        DataProvider dtBase = new DataProvider();

        public FormSach()
        {
            InitializeComponent();
        }

        private void FormSach_Load(object sender, EventArgs e)
        {
            // Khi form mở lên thì load dữ liệu ngay
            LoadComboBoxLoaiSach();
            LoadDataSach();
        }

        // 1. Hàm load danh sách Sách lên lưới
        void LoadDataSach()
        {
            string sql = "SELECT * FROM tbl_sach";
            dgvSach.DataSource = dtBase.ExecuteQuery(sql);

            // Đặt lại tên cột cho đẹp
            dgvSach.Columns["ma_sach"].HeaderText = "Mã Sách";
            dgvSach.Columns["ten_sach"].HeaderText = "Tên Sách";
            dgvSach.Columns["tac_gia"].HeaderText = "Tác Giả";
            dgvSach.Columns["so_luong"].HeaderText = "Số Lượng";
            dgvSach.Columns["don_gia_ban"].HeaderText = "Đơn Giá";
            dgvSach.Columns["ma_loai_sach"].HeaderText = "Mã Loại";
            dgvSach.Columns["hinh_anh"].Visible = false; // Ẩn cột hình ảnh nếu không cần
        }

        // 2. Hàm load Loại Sách vào ComboBox
        void LoadComboBoxLoaiSach()
        {
            string sql = "SELECT * FROM tbl_loai_sach";
            DataTable dt = dtBase.ExecuteQuery(sql);

            cmbLoaiSach.DataSource = dt;
            cmbLoaiSach.DisplayMember = "ten_loai_sach"; // Hiển thị tên
            cmbLoaiSach.ValueMember = "ma_loai_sach";   // Giá trị ngầm là mã
        }

        // 3. Sự kiện khi click vào một dòng trên lưới -> Đổ dữ liệu lên ô nhập
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Tránh click vào tiêu đề cột
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];

                txtMaSach.Text = row.Cells["ma_sach"].Value.ToString();
                txtTenSach.Text = row.Cells["ten_sach"].Value.ToString();
                txtTacGia.Text = row.Cells["tac_gia"].Value.ToString();
                txtSoLuong.Text = row.Cells["so_luong"].Value.ToString();
                txtGiaBan.Text = row.Cells["don_gia_ban"].Value.ToString();

                // Chọn lại Combobox cho đúng loại
                if (row.Cells["ma_loai_sach"].Value.ToString() != "")
                {
                    cmbLoaiSach.SelectedValue = row.Cells["ma_loai_sach"].Value;
                }
            }
        }

        // 4. Nút THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenSach.Text == "") { MessageBox.Show("Chưa nhập tên sách!"); return; }

            // Lấy giá trị từ form
            string ten = txtTenSach.Text;
            string tacgia = txtTacGia.Text;
            string gia = txtGiaBan.Text == "" ? "0" : txtGiaBan.Text;
            string soluong = txtSoLuong.Text == "" ? "0" : txtSoLuong.Text;
            string maloai = cmbLoaiSach.SelectedValue.ToString();

            // Câu lệnh INSERT
            string sql = "INSERT INTO tbl_sach (ten_sach, tac_gia, don_gia_ban, so_luong, ma_loai_sach) " +
                         "VALUES (N'" + ten + "', N'" + tacgia + "', " + gia + ", " + soluong + ", " + maloai + ")";

            if (dtBase.ExecuteNonQuery(sql) > 0)
            {
                MessageBox.Show("Thêm thành công!");
                LoadDataSach(); // Load lại lưới
                btnLamMoi_Click(null, null); // Xóa trắng ô nhập
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        // 5. Nút SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text == "") { MessageBox.Show("Chọn sách cần sửa trước!"); return; }

            string ma = txtMaSach.Text;
            string ten = txtTenSach.Text;
            string tacgia = txtTacGia.Text;
            string gia = txtGiaBan.Text;
            string soluong = txtSoLuong.Text;
            string maloai = cmbLoaiSach.SelectedValue.ToString();

            string sql = "UPDATE tbl_sach SET " +
                         "ten_sach = N'" + ten + "', " +
                         "tac_gia = N'" + tacgia + "', " +
                         "don_gia_ban = " + gia + ", " +
                         "so_luong = " + soluong + ", " +
                         "ma_loai_sach = " + maloai + " " +
                         "WHERE ma_sach = " + ma;

            if (dtBase.ExecuteNonQuery(sql) > 0)
            {
                MessageBox.Show("Sửa thành công!");
                LoadDataSach();
            }
        }

        // 6. Nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text == "") { MessageBox.Show("Chọn sách cần xóa!"); return; }

            if (MessageBox.Show("Bạn có chắc muốn xóa sách này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string ma = txtMaSach.Text;

                // Lưu ý: Nếu sách đã có trong hóa đơn thì không xóa được (do ràng buộc khóa ngoại)
                // Cần xử lý try-catch bên DataProvider hoặc ở đây
                string sql = "DELETE FROM tbl_sach WHERE ma_sach = " + ma;

                // Kiểm tra kết quả
                if (dtBase.ExecuteNonQuery(sql) > 0)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDataSach();
                    btnLamMoi_Click(null, null);
                }
            }
        }

        // 7. Nút LÀM MỚI (Xóa trắng các ô nhập)
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtTacGia.Text = "";
            txtSoLuong.Text = "0";
            txtGiaBan.Text = "0";
            cmbLoaiSach.SelectedIndex = 0;
            txtTenSach.Focus();
        }
        // --- LOGIC TÌM KIẾM ---
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            // Sự kiện này chạy ngay lập tức khi bạn gõ phím
            string keyword = txtTimKiem.Text.Trim();

            // Câu lệnh SQL tìm kiếm gần đúng (LIKE)
            // Tìm theo tên sách HOẶC tên tác giả
            string sql = "SELECT * FROM tbl_sach WHERE " +
                         "ten_sach LIKE N'%" + keyword + "%' OR " +
                         "tac_gia LIKE N'%" + keyword + "%'";

            // Load lại dữ liệu lên lưới theo từ khóa mới
            dgvSach.DataSource = dtBase.ExecuteQuery(sql);
        }

        // --- LOGIC XUẤT EXCEL ---
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvSach.Rows.Count == 0 || dgvSach.Rows.Count == 1) // Count = 1 là dòng tiêu đề trống
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            try
            {
                // 1. Tạo các đối tượng Excel
                Excel.Application exApp = new Excel.Application();
                Excel.Workbook exBook = exApp.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                Excel.Worksheet exSheet = (Excel.Worksheet)exBook.Worksheets[1];

                // 2. Định dạng chung
                Excel.Range tenCuaHang = (Excel.Range)exSheet.Cells[1, 1];
                tenCuaHang.Font.Size = 12;
                tenCuaHang.Font.Bold = true;
                tenCuaHang.Value = "CỬA HÀNG SÁCH GEMINI";

                Excel.Range header = (Excel.Range)exSheet.Cells[3, 1];
                exSheet.get_Range("A3:F3").Merge(true); // Gộp ô tiêu đề
                header.Font.Size = 14;
                header.Font.Bold = true;
                header.Value = "DANH SÁCH SÁCH HIỆN CÓ";

                // 3. Viết tiêu đề cột (Lấy từ DataGridView)
                // Lưu ý: Excel bắt đầu từ dòng 1, cột 1 (không phải 0)
                int i = 0; // Cột trong DataGridView
                int j = 0; // Cột trong Excel

                // Cột Header bắt đầu in từ dòng 5
                for (i = 0; i < dgvSach.Columns.Count; i++)
                {
                    if (dgvSach.Columns[i].Visible) // Chỉ xuất cột nào đang hiện
                    {
                        j++;
                        exSheet.Cells[5, j] = dgvSach.Columns[i].HeaderText;
                    }
                }

                // 4. Viết dữ liệu (Duyệt qua các dòng)
                int rowStart = 6; // Dữ liệu bắt đầu từ dòng 6
                for (int k = 0; k < dgvSach.Rows.Count - 1; k++) // -1 vì dòng cuối là dòng trống để nhập
                {
                    j = 0;
                    for (i = 0; i < dgvSach.Columns.Count; i++)
                    {
                        if (dgvSach.Columns[i].Visible)
                        {
                            j++;
                            // Dữ liệu dòng k, cột i
                            exSheet.Cells[k + rowStart, j] = dgvSach.Rows[k].Cells[i].Value.ToString();
                        }
                    }
                }

                // 5. Tự động căn chỉnh cột cho đẹp
                exSheet.Columns.AutoFit();

                // 6. Hiển thị hộp thoại lưu file
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Excel Files|*.xlsx;*.xls";
                save.FileName = "DanhSachSach_" + DateTime.Now.ToString("ddMMyyyy"); // Tên file mặc định

                if (save.ShowDialog() == DialogResult.OK)
                {
                    exBook.SaveAs(save.FileName);
                    MessageBox.Show("Xuất file thành công!");
                    exApp.Quit(); // Thoát ứng dụng Excel ngầm
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
    }
}
