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
    public partial class FormLoaiSach : Form
    {
        DataProvider dtBase = new DataProvider();

        public FormLoaiSach()
        {
            InitializeComponent();
        }

        private void FormLoaiSach_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            string sql = "SELECT * FROM tbl_loai_sach";
            dgvLoaiSach.DataSource = dtBase.ExecuteQuery(sql);

            dgvLoaiSach.Columns[0].HeaderText = "Mã Loại";
            dgvLoaiSach.Columns[1].HeaderText = "Tên Loại Sách";
        }

        private void dgvLoaiSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaLoai.Text = dgvLoaiSach.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTenLoai.Text = dgvLoaiSach.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenLoai.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên loại sách!");
                return;
            }

            string sql = "INSERT INTO tbl_loai_sach (ten_loai_sach) VALUES (N'" + txtTenLoai.Text + "')";

            if (dtBase.ExecuteNonQuery(sql) > 0)
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                btnLamMoi_Click(null, null);
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == "")
            {
                MessageBox.Show("Chọn loại sách cần sửa!");
                return;
            }

            string sql = "UPDATE tbl_loai_sach SET ten_loai_sach = N'" + txtTenLoai.Text + "' WHERE ma_loai_sach = " + txtMaLoai.Text;

            if (dtBase.ExecuteNonQuery(sql) > 0)
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == "")
            {
                MessageBox.Show("Chọn loại sách cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa? Nếu loại sách này đang có Sách, bạn sẽ không thể xóa!", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // Lưu ý: Nếu trong bảng tbl_sach đang có sách thuộc loại này -> SQL Server sẽ báo lỗi (do khóa ngoại)
                string sql = "DELETE FROM tbl_loai_sach WHERE ma_loai_sach = " + txtMaLoai.Text;

                // DataProvider của bạn đã có try-catch nên nếu lỗi khóa ngoại nó sẽ hiện thông báo lỗi của SQL
                if (dtBase.ExecuteNonQuery(sql) > 0)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    btnLamMoi_Click(null, null);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";
            txtTenLoai.Focus();
        }
        

        private void txtTimKiemls_TextChanged_1(object sender, EventArgs e)
        {
            // Sự kiện này chạy ngay lập tức khi bạn gõ phím
            string keyword = txtTimKiemls.Text.Trim();

            // Câu lệnh SQL tìm kiếm gần đúng (LIKE)
            // Tìm theo tên sách HOẶC tên tác giả
            string sql = "SELECT * FROM tbl_loai_sach WHERE " +
                         "ten_loai_sach LIKE N'%" + keyword + "%' OR " +
                         "ma_loai_sach LIKE N'%" + keyword + "%'";

            // Load lại dữ liệu lên lưới theo từ khóa mới
            dgvLoaiSach.DataSource = dtBase.ExecuteQuery(sql);
        }
    }
}