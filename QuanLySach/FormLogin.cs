using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // Thư viện để kết nối SQL


namespace QuanLySach
{
    public partial class FormLogin : Form
    {
        // CHÚ Ý: Bạn cần thay đổi chuỗi kết nối này cho phù hợp với máy của bạn
        // Data Source=.; : Dấu chấm nghĩa là máy local. Nếu lỗi, thử thay bằng tên máy tính hoặc .\SQLEXPRESS
        string strKetNoi = "Data Source=.;Initial Catalog=QuanLySach;Integrated Security=True";

        public FormLogin()
        {
            InitializeComponent();
        }

        // Sự kiện khi ấn nút Đăng Nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu nhập vào
            string email = txtEmail.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kết nối CSDL để kiểm tra
            try
            {
                using (SqlConnection conn = new SqlConnection(strKetNoi))
                {
                    conn.Open();

                    // Câu lệnh SQL: Đếm xem có bao nhiêu dòng trùng Email và Mật khẩu
                    // Sử dụng Parameter (@email, @pass) để chống hack SQL Injection
                    string sql = "SELECT COUNT(*) FROM DangNhap WHERE email = @email AND MatKhau = @pass";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pass", matKhau);

                    // Thực thi và lấy kết quả số lượng
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 3. Ẩn Form đăng nhập và Mở Form chính (FormMain)
                        //FormMain fMain = new FormMain();
                        FormMDI fMDI = new FormMDI();
                        this.Hide(); // Ẩn form login đi
                        //fMain.ShowDialog();
                        fMDI.ShowDialog();// Hiện form main

                        // Khi FormMain đóng lại thì đóng luôn ứng dụng (để không bị chạy ngầm)
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Email hoặc Mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhau.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện khi ấn nút Thoát
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
