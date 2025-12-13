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
    public partial class FormNhapKho : Form
    {
        DataProvider dtBase = new DataProvider();
        DataTable dtGioHang; // Bảng tạm (Giỏ hàng)

        public FormNhapKho()
        {
            InitializeComponent();
        }

        private void FormNhapKho_Load(object sender, EventArgs e)
        {
            LoadCombobox();
            KhoiTaoGioHang();
        }

        // 1. Load dữ liệu vào ComboBox
        void LoadCombobox()
        {
            // Load Nhà cung cấp
            cmbNhaCungCap.DataSource = dtBase.ExecuteQuery("SELECT * FROM tbl_nha_cung_cap");
            cmbNhaCungCap.DisplayMember = "ten_nha_cung_cap";
            cmbNhaCungCap.ValueMember = "ma_nha_cung_cap";

            // Load Sách (Lấy cả Mã và Tên)
            cmbSach.DataSource = dtBase.ExecuteQuery("SELECT ma_sach, ten_sach FROM tbl_sach");
            cmbSach.DisplayMember = "ten_sach";
            cmbSach.ValueMember = "ma_sach";
        }

        // 2. Tạo bảng tạm để chứa dữ liệu trên lưới (Chưa lưu vào DB)
        void KhoiTaoGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSach"); // Kiểu string vì mã sách là S001...
            dtGioHang.Columns.Add("TenSach");
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia"); // Cột tự tính công thức

            dgvNhapKho.DataSource = dtGioHang;

            // Format hiển thị tiền tệ
            dgvNhapKho.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvNhapKho.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }

        // 3. Nút THÊM: Đưa sách vào lưới tạm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtSoLuong.Text == "" || txtGiaNhap.Text == "")
            {
                MessageBox.Show("Vui lòng nhập số lượng và giá nhập!");
                return;
            }

            string maSach = cmbSach.SelectedValue.ToString();
            string tenSach = cmbSach.Text;
            int soLuong = int.Parse(txtSoLuong.Text);
            decimal giaNhap = decimal.Parse(txtGiaNhap.Text);

            // Kiểm tra trùng: Nếu sách đã có trong lưới thì cộng dồn số lượng
            foreach (DataRow row in dtGioHang.Rows)
            {
                if (row["MaSach"].ToString() == maSach)
                {
                    row["SoLuong"] = (int)row["SoLuong"] + soLuong;
                    row["DonGia"] = giaNhap; // Cập nhật giá mới nhất nếu muốn
                    TinhTongTien();
                    return;
                }
            }

            // Nếu chưa có thì thêm dòng mới
            dtGioHang.Rows.Add(maSach, tenSach, soLuong, giaNhap);
            TinhTongTien();
        }

        // Hàm tính tổng tiền hiển thị góc dưới
        void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in dtGioHang.Rows)
            {
                tong += Convert.ToDecimal(row["ThanhTien"]);
            }
            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";
        }

        // 4. Nút LƯU: Ghi dữ liệu thật vào SQL
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sách nào trong phiếu nhập!");
                return;
            }

            try
            {
                string maNCC = cmbNhaCungCap.SelectedValue.ToString();
                string ngayNhap = dtpNgayNhap.Value.ToString("yyyy-MM-dd");

                // BƯỚC 1: Insert bảng Cha (tbl_phieu_nhap) và lấy ID vừa tạo
                // Dùng SCOPE_IDENTITY() để lấy ID tự tăng mới nhất
                string sqlPhieu = $"INSERT INTO tbl_phieu_nhap (ma_nha_cung_cap, ngay_lap_phieu_nhap) VALUES ({maNCC}, '{ngayNhap}'); SELECT SCOPE_IDENTITY();";

                // ExecuteScalar trả về giá trị ô đầu tiên (chính là ID phiếu nhập)
                DataTable dtID = dtBase.ExecuteQuery(sqlPhieu);

                if (dtID.Rows.Count > 0 && dtID.Rows[0][0].ToString() != "")
                {
                    string maPhieuNhap = dtID.Rows[0][0].ToString();

                    // BƯỚC 2: Duyệt lưới để Insert bảng Con và Update Kho
                    foreach (DataRow row in dtGioHang.Rows)
                    {
                        string maSach = row["MaSach"].ToString();
                        string sl = row["SoLuong"].ToString();
                        string gia = row["DonGia"].ToString();

                        // 2.1 Insert Chi Tiết
                        string sqlChiTiet = $"INSERT INTO tbl_chi_tiet_phieu_nhap (ma_phieu_nhap, ma_sach, so_luong, don_gia_nhap) VALUES ({maPhieuNhap}, '{maSach}', {sl}, {gia})";
                        dtBase.ExecuteNonQuery(sqlChiTiet);

                        // 2.2 Update Số Lượng Tồn Kho (Cộng dồn)
                        string sqlUpdateKho = $"UPDATE tbl_sach SET so_luong = so_luong + {sl} WHERE ma_sach = '{maSach}'";
                        dtBase.ExecuteNonQuery(sqlUpdateKho);
                    }

                    MessageBox.Show("Nhập kho thành công!");
                    this.Close(); // Đóng form để quay về danh sách phiếu
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập kho: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
