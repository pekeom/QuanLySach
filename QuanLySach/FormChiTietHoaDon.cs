using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLySach
{
    public partial class FormChiTietHoaDon : Form
    {
        // Biến nhận Mã Hóa Đơn từ Form cha
        string maHD = "";

        // --- CẤU HÌNH KẾT NỐI (Sửa lại nếu cần) ---
        string strCon = @"Data Source=DESKTOP-8F8PNHD;Initial Catalog=QuanLySach;Integrated Security=True";
        SqlConnection sqlCon = null;

        public FormChiTietHoaDon(string maHoaDonCanXem)
        {
            InitializeComponent();
            maHD = maHoaDonCanXem;
            // lblTieuDe.Text = "Chi tiết hóa đơn số: " + maHD;
        }

        private void FormChiTietHoaDon_Load(object sender, EventArgs e)
        {
            sqlCon = new SqlConnection(strCon);
            try
            {
                sqlCon.Open();
                LoadCboSach();          // Tải danh sách sách vào ComboBox
                LoadDataChiTiet();      // Tải dữ liệu lên lưới
                UpdateTongTienVaLuuDB();// Tính toán lại tiền ngay khi mở
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message); }
        }

        // --- 1. TẢI DANH SÁCH SÁCH VÀO COMBOBOX ---
        void LoadCboSach()
        {
            // Lấy cột 'don_gia_ban' từ bảng Sách để gợi ý giá (nếu bảng Sách của bạn cột này tên là don_gia thì sửa lại chỗ này)
            SqlDataAdapter da = new SqlDataAdapter("SELECT ma_sach, ten_sach, don_gia_ban FROM tbl_sach", sqlCon);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboSach.DataSource = dt;
            cboSach.DisplayMember = "ten_sach";
            cboSach.ValueMember = "ma_sach";
            cboSach.SelectedIndex = -1;
        }

        // --- 2. TẢI DỮ LIỆU CHI TIẾT LÊN LƯỚI ---
        void LoadDataChiTiet()
        {
            // [QUAN TRỌNG] Đã sửa 'don_gia' thành 'don_gia_ban' để khớp với SQL
            string sql = "SELECT b.ten_sach, a.ma_sach, a.so_luong, a.don_gia_ban, a.thanh_tien " +
                         "FROM tbl_chi_tiet_hoa_don a JOIN tbl_sach b ON a.ma_sach = b.ma_sach " +
                         "WHERE a.ma_hoa_don = '" + maHD + "'";

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, sqlCon);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChiTiet.DataSource = dt;

                // Đặt tên cột hiển thị tiếng Việt
                dgvChiTiet.Columns["ten_sach"].HeaderText = "Tên Sách";
                dgvChiTiet.Columns["so_luong"].HeaderText = "Số Lượng";
                dgvChiTiet.Columns["don_gia_ban"].HeaderText = "Đơn Giá"; // Header hiển thị
                dgvChiTiet.Columns["thanh_tien"].HeaderText = "Thành Tiền";

                // Ẩn cột mã sách cho đẹp
                if (dgvChiTiet.Columns.Contains("ma_sach"))
                    dgvChiTiet.Columns["ma_sach"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // --- 3. HÀM TÍNH TỔNG TIỀN VÀ CẬP NHẬT LẠI HÓA ĐƠN ---
        void UpdateTongTienVaLuuDB()
        {
            try
            {
                string sqlSum = "SELECT SUM(thanh_tien) FROM tbl_chi_tiet_hoa_don WHERE ma_hoa_don = @ma";
                SqlCommand cmdSum = new SqlCommand(sqlSum, sqlCon);
                cmdSum.Parameters.AddWithValue("@ma", maHD);

                object result = cmdSum.ExecuteScalar();
                double tong = 0;
                if (result != DBNull.Value && result != null)
                {
                    tong = Convert.ToDouble(result);
                }

                // Hiển thị lên Label
                lblTongTien.Text = "Tổng cộng: " + string.Format("{0:#,##0}", tong);

                // Cập nhật ngược lại vào bảng Hóa Đơn
                string sqlUpdate = "UPDATE tbl_hoa_don SET tong_tien = @tong WHERE ma_hoa_don = @ma";
                SqlCommand cmdUpd = new SqlCommand(sqlUpdate, sqlCon);
                cmdUpd.Parameters.AddWithValue("@tong", tong);
                cmdUpd.Parameters.AddWithValue("@ma", maHD);
                cmdUpd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi cập nhật tiền: " + ex.Message); }
        }

        // --- XỬ LÝ KHI CHỌN SÁCH ---
        private void cboSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSach.SelectedIndex != -1)
            {
                DataRowView row = (DataRowView)cboSach.SelectedItem;

                // Lấy giá bán từ bảng Sách đổ vào ô Đơn giá
                // Kiểm tra xem bảng Sách của bạn dùng 'don_gia' hay 'don_gia_ban'
                if (row.Row.Table.Columns.Contains("don_gia_ban"))
                    txtDonGia.Text = row["don_gia_ban"].ToString();
                else if (row.Row.Table.Columns.Contains("don_gia")) // Phòng hờ bảng Sách dùng tên cũ
                    txtDonGia.Text = row["don_gia"].ToString();
                else
                    txtDonGia.Text = "0";

                TinhThanhTien();
            }
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        void TinhThanhTien()
        {
            double sl = 0, gia = 0;
            double.TryParse(txtSoLuong.Text, out sl);
            double.TryParse(txtDonGia.Text, out gia);
            txtThanhTien.Text = (sl * gia).ToString();
        }

        // --- 4. NÚT THÊM SÁCH ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboSach.SelectedIndex == -1 || txtSoLuong.Text == "")
            {
                MessageBox.Show("Vui lòng chọn sách và nhập số lượng!");
                return;
            }

            try
            {
                string maSach = cboSach.SelectedValue.ToString();

                // Kiểm tra xem sách này đã có trong hóa đơn chưa
                string sqlCheck = "SELECT COUNT(*) FROM tbl_chi_tiet_hoa_don WHERE ma_hoa_don='" + maHD + "' AND ma_sach='" + maSach + "'";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, sqlCon);

                if ((int)cmdCheck.ExecuteScalar() > 0)
                {
                    // Đã có -> Cập nhật số lượng và giá
                    // [SỬA] don_gia -> don_gia_ban
                    string sqlUpd = "UPDATE tbl_chi_tiet_hoa_don SET so_luong=@sl, don_gia_ban=@gia, thanh_tien=@tt " +
                                    "WHERE ma_hoa_don=@maHD AND ma_sach=@maSach";
                    SqlCommand cmd = new SqlCommand(sqlUpd, sqlCon);
                    cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);
                    cmd.Parameters.AddWithValue("@gia", txtDonGia.Text);
                    cmd.Parameters.AddWithValue("@tt", txtThanhTien.Text);
                    cmd.Parameters.AddWithValue("@maHD", maHD);
                    cmd.Parameters.AddWithValue("@maSach", maSach);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    // Chưa có -> Thêm mới
                    // [SỬA] don_gia -> don_gia_ban
                    string sqlIns = "INSERT INTO tbl_chi_tiet_hoa_don (ma_hoa_don, ma_sach, so_luong, don_gia_ban, thanh_tien) " +
                                    "VALUES (@maHD, @maSach, @sl, @gia, @tt)";
                    SqlCommand cmd = new SqlCommand(sqlIns, sqlCon);
                    cmd.Parameters.AddWithValue("@maHD", maHD);
                    cmd.Parameters.AddWithValue("@maSach", maSach);
                    cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);
                    cmd.Parameters.AddWithValue("@gia", txtDonGia.Text);
                    cmd.Parameters.AddWithValue("@tt", txtThanhTien.Text);
                    cmd.ExecuteNonQuery();
                }

                LoadDataChiTiet();       // Tải lại lưới
                UpdateTongTienVaLuuDB(); // Cập nhật tổng tiền
            }
            catch (Exception ex) { MessageBox.Show("Lỗi Thêm: " + ex.Message); }
        }

        // --- 5. NÚT XÓA SÁCH ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cboSach.SelectedIndex == -1) return;
            if (MessageBox.Show("Bạn muốn xóa sách này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string maSach = cboSach.SelectedValue.ToString();
                    string sql = "DELETE FROM tbl_chi_tiet_hoa_don WHERE ma_hoa_don='" + maHD + "' AND ma_sach='" + maSach + "'";
                    SqlCommand cmd = new SqlCommand(sql, sqlCon);
                    cmd.ExecuteNonQuery();

                    LoadDataChiTiet();
                    UpdateTongTienVaLuuDB();

                    // Xóa trắng ô nhập
                    txtSoLuong.Text = ""; txtThanhTien.Text = ""; txtDonGia.Text = "";
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        // --- 6. SỰ KIỆN CHỌN DÒNG TRÊN LƯỚI ---
        private void dgvChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChiTiet.Rows[e.RowIndex];
                cboSach.SelectedValue = row.Cells["ma_sach"].Value.ToString();
                txtSoLuong.Text = row.Cells["so_luong"].Value.ToString();

                // [SỬA] Lấy giá trị từ cột 'don_gia_ban'
                if (row.Cells["don_gia_ban"].Value != null)
                    txtDonGia.Text = row.Cells["don_gia_ban"].Value.ToString();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}