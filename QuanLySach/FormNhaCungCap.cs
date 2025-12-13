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
    public partial class FormNhaCungCap : Form
    {
        DataProvider dtBase = new DataProvider();

        public FormNhaCungCap()
        {
            InitializeComponent();
        }

        private void FormNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            dgvNCC.DataSource = dtBase.ExecuteQuery("SELECT * FROM tbl_nha_cung_cap");
            dgvNCC.Columns[0].HeaderText = "Mã NCC";
            dgvNCC.Columns[1].HeaderText = "Tên Nhà Cung Cấp";
            dgvNCC.Columns[2].HeaderText = "Địa Chỉ";
            dgvNCC.Columns[3].HeaderText = "SĐT";
            dgvNCC.Columns[4].HeaderText = "Email";
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNCC.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells[0].Value.ToString();
                txtTenNCC.Text = row.Cells[1].Value.ToString();
                txtDiaChi.Text = row.Cells[2].Value.ToString();
                txtSDT.Text = row.Cells[3].Value.ToString();
                txtEmail.Text = row.Cells[4].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenNCC.Text == "") return;

            string sql = $"INSERT INTO tbl_nha_cung_cap (ten_nha_cung_cap, dia_chi, so_dien_thoai, email) " +
                         $"VALUES (N'{txtTenNCC.Text}', N'{txtDiaChi.Text}', '{txtSDT.Text}', '{txtEmail.Text}')";

            if (dtBase.ExecuteNonQuery(sql) > 0)
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                btnLamMoi_Click(null, null);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaNCC.Text == "") return;

            string sql = $"UPDATE tbl_nha_cung_cap SET " +
                         $"ten_nha_cung_cap = N'{txtTenNCC.Text}', " +
                         $"dia_chi = N'{txtDiaChi.Text}', " +
                         $"so_dien_thoai = '{txtSDT.Text}', " +
                         $"email = '{txtEmail.Text}' " +
                         $"WHERE ma_nha_cung_cap = {txtMaNCC.Text}";

            if (dtBase.ExecuteNonQuery(sql) > 0)
            {
                MessageBox.Show("Sửa thành công!");
                LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNCC.Text == "") return;

            if (MessageBox.Show("Bạn có chắc muốn xóa NCC này? Nếu đã có phiếu nhập từ NCC này thì không thể xóa!", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string sql = $"DELETE FROM tbl_nha_cung_cap WHERE ma_nha_cung_cap = {txtMaNCC.Text}";
                    if (dtBase.ExecuteNonQuery(sql) > 0)
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                        btnLamMoi_Click(null, null);
                    }
                }
                catch
                {
                    MessageBox.Show("Lỗi: Không thể xóa vì Nhà cung cấp này đang có dữ liệu trong Phiếu Nhập!");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaNCC.ResetText();
            txtTenNCC.ResetText();
            txtDiaChi.ResetText();
            txtSDT.ResetText();
            txtEmail.ResetText();
        }
    }
}
