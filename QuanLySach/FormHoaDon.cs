using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;



namespace QuanLySach
{
    public partial class FormHoaDon : Form
    {
        // --- 1. CẤU HÌNH KẾT NỐI ---
        string strCon = @"Data Source=DESKTOP-8F8PNHD;Initial Catalog=QuanLySach;Integrated Security=True";
        SqlConnection sqlCon = null;

        // Biến cờ: True = Đang Thêm, False = Đang Sửa
        bool isThem = false;

        public FormHoaDon()
        {
            InitializeComponent();
        }

        // --- 2. FORM LOAD ---
        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                sqlCon = new SqlConnection(strCon);
                sqlCon.Open();

                // [FIX LỖI DATABASE] Tự động xóa khóa ngoại gây lỗi nếu có
                try
                {
                    string sqlFix = "IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK__tbl_hoa_d__ma_kh__5812160E') " +
                                    "ALTER TABLE tbl_hoa_don DROP CONSTRAINT FK__tbl_hoa_d__ma_kh__5812160E";
                    new SqlCommand(sqlFix, sqlCon).ExecuteNonQuery();
                }
                catch { }

                LoadData();            // Tải danh sách Hóa đơn
                LoadComboNhaCungCap(); // Tải danh sách Nhà cung cấp
                ResetControl(true);    // Khóa các ô nhập lại
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // --- 3. CÁC HÀM HỖ TRỢ ---
        void LoadData()
        {
            try
            {
                string sql = "SELECT a.ma_hoa_don, a.ngay_lap_hoa_don, a.tong_tien, b.ten_nha_cung_cap, a.ma_khach_hang " +
                             "FROM tbl_hoa_don a " +
                             "LEFT JOIN tbl_nha_cung_cap b ON a.ma_khach_hang = b.ma_nha_cung_cap";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvHoaDon.DataSource = dt;

                // Đặt tên cột tiếng Việt
                dgvHoaDon.Columns["ma_hoa_don"].HeaderText = "Mã HĐ";
                dgvHoaDon.Columns["ngay_lap_hoa_don"].HeaderText = "Ngày Lập";
                dgvHoaDon.Columns["ten_nha_cung_cap"].HeaderText = "Nhà Cung Cấp";
                dgvHoaDon.Columns["tong_tien"].HeaderText = "Tổng Tiền";

                if (dgvHoaDon.Columns.Contains("ma_khach_hang"))
                    dgvHoaDon.Columns["ma_khach_hang"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        void LoadComboNhaCungCap()
        {
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT ma_nha_cung_cap, ten_nha_cung_cap FROM tbl_nha_cung_cap", sqlCon);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cboKhachHang.DataSource = dt;
                cboKhachHang.DisplayMember = "ten_nha_cung_cap";
                cboKhachHang.ValueMember = "ma_nha_cung_cap";
                cboKhachHang.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải ComboBox: " + ex.Message); }
        }

        void ResetControl(bool trangThaiKhoa)
        {
            btnThem.Enabled = trangThaiKhoa;
            btnSua.Enabled = trangThaiKhoa;
            btnXoa.Enabled = trangThaiKhoa;
            btnChiTiet.Enabled = trangThaiKhoa;
            btnIn.Enabled = trangThaiKhoa;
            btnLuu.Enabled = !trangThaiKhoa;

            txtMaHD.Enabled = !trangThaiKhoa && isThem;
            cboKhachHang.Enabled = !trangThaiKhoa;
            dtpNgayLap.Enabled = !trangThaiKhoa;
            txtTongTien.Enabled = !trangThaiKhoa;
        }

        // --- 4. CÁC NÚT CHỨC NĂNG ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true;
            ResetControl(false);
            txtMaHD.Text = "";
            cboKhachHang.SelectedIndex = -1;
            dtpNgayLap.Value = DateTime.Now;
            txtTongTien.Text = "0";
            txtMaHD.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "")
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }
            isThem = false;
            ResetControl(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "") { MessageBox.Show("Chưa nhập Mã Hóa Đơn!"); txtMaHD.Focus(); return; }
            if (cboKhachHang.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Nhà Cung Cấp!"); return; }

            double tongTien = 0;
            double.TryParse(txtTongTien.Text, out tongTien);

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = sqlCon;

                if (isThem)
                {
                    // Kiểm tra trùng
                    SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM tbl_hoa_don WHERE ma_hoa_don = @ma", sqlCon);
                    cmdCheck.Parameters.AddWithValue("@ma", txtMaHD.Text);
                    if ((int)cmdCheck.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Mã này đã tồn tại!");
                        return;
                    }

                    // Insert
                    cmd.CommandText = "SET IDENTITY_INSERT tbl_hoa_don ON; " +
                                      "INSERT INTO tbl_hoa_don (ma_hoa_don, ngay_lap_hoa_don, ma_khach_hang, tong_tien) " +
                                      "VALUES (@ma, @ngay, @mancc, @tongtien); " +
                                      "SET IDENTITY_INSERT tbl_hoa_don OFF;";
                }
                else
                {
                    // Update
                    cmd.CommandText = "UPDATE tbl_hoa_don SET ngay_lap_hoa_don=@ngay, ma_khach_hang=@mancc, tong_tien=@tongtien " +
                                      "WHERE ma_hoa_don=@ma";
                }

                cmd.Parameters.AddWithValue("@ma", txtMaHD.Text);
                cmd.Parameters.AddWithValue("@ngay", dtpNgayLap.Value);
                cmd.Parameters.AddWithValue("@mancc", cboKhachHang.SelectedValue);
                cmd.Parameters.AddWithValue("@tongtien", tongTien);

                cmd.ExecuteNonQuery();

                MessageBox.Show(isThem ? "Thêm mới thành công!" : "Cập nhật thành công!");
                LoadData();
                ResetControl(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Lưu: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "") return;

            if (MessageBox.Show("Bạn muốn xóa hóa đơn " + txtMaHD.Text + "?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    new SqlCommand("DELETE FROM tbl_chi_tiet_hoa_don WHERE ma_hoa_don = " + txtMaHD.Text, sqlCon).ExecuteNonQuery();
                    new SqlCommand("DELETE FROM tbl_hoa_don WHERE ma_hoa_don = " + txtMaHD.Text, sqlCon).ExecuteNonQuery();
                    LoadData();
                    txtMaHD.Text = ""; txtTongTien.Text = ""; cboKhachHang.SelectedIndex = -1;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        // --- 5. CLICK VÀO LƯỚI ---
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["ma_hoa_don"].Value.ToString();

                if (row.Cells["ngay_lap_hoa_don"].Value != DBNull.Value)
                    dtpNgayLap.Value = Convert.ToDateTime(row.Cells["ngay_lap_hoa_don"].Value);

                if (row.Cells["ma_khach_hang"].Value != DBNull.Value)
                    cboKhachHang.SelectedValue = row.Cells["ma_khach_hang"].Value;

                txtTongTien.Text = row.Cells["tong_tien"].Value.ToString();
            }
        }

        // --- 6. XEM CHI TIẾT ---
        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "") { MessageBox.Show("Vui lòng chọn hóa đơn!"); return; }

            FormChiTietHoaDon frm = new FormChiTietHoaDon(txtMaHD.Text);
            frm.ShowDialog();

            LoadData(); // Load lại để cập nhật tiền

            // Cập nhật lại số tiền lên TextBox ngay lập tức
            foreach (DataGridViewRow row in dgvHoaDon.Rows)
            {
                if (row.Cells["ma_hoa_don"].Value.ToString() == txtMaHD.Text)
                {
                    txtTongTien.Text = row.Cells["tong_tien"].Value.ToString();
                    break;
                }
            }
        }

        // --- 7. NÚT IN HÓA ĐƠN (DÙNG CRYSTAL REPORT) ---
        // Code này nằm trong FormHoaDon.cs nhé
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "") return;

            try
            {
                // 1. Khởi tạo Dataset chuẩn của bạn
                QuanLySachDataSet ds = new QuanLySachDataSet();

                // 2. Lấy Hóa Đơn (Fill thẳng vào bảng trong Dataset)
                SqlDataAdapter daHD = new SqlDataAdapter("SELECT * FROM tbl_hoa_don WHERE ma_hoa_don = " + txtMaHD.Text, sqlCon);
                daHD.Fill(ds.tbl_hoa_don);

                // 3. Lấy Chi Tiết
                SqlDataAdapter daCT = new SqlDataAdapter("SELECT * FROM tbl_chi_tiet_hoa_don WHERE ma_hoa_don = " + txtMaHD.Text, sqlCon);
                daCT.Fill(ds.tbl_chi_tiet_hoa_don);

                // 4. Lấy Sách
                SqlDataAdapter daSach = new SqlDataAdapter("SELECT * FROM tbl_sach", sqlCon);
                daSach.Fill(ds.tbl_sach);

                // 5. LẤY NHÀ CUNG CẤP (QUAN TRỌNG)
                // Lấy ông NCC có mã trùng với mã khách trong hóa đơn
                string sqlNCC = "SELECT * FROM tbl_nha_cung_cap WHERE ma_nha_cung_cap = (SELECT ma_khach_hang FROM tbl_hoa_don WHERE ma_hoa_don = " + txtMaHD.Text + ")";
                SqlDataAdapter daNCC = new SqlDataAdapter(sqlNCC, sqlCon);
                // Fill đúng vào bảng tbl_nha_cung_cap
                daNCC.Fill(ds.tbl_nha_cung_cap);

                // 6. HIỂN THỊ VÀ XÓA BỘ LỌC
                ReportInHoaDon rpt = new ReportInHoaDon();
                rpt.SetDataSource(ds);

                rpt.Refresh();                  
                rpt.RecordSelectionFormula = "";

                FormInHoaDon frm = new FormInHoaDon(rpt);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
    }
    
    
    
        
    










