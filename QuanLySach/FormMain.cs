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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        // --- HÀM HỖ TRỢ MỞ FORM CON ---
        // Hàm này giúp đóng form cũ đang mở và mở form mới vào Panel
        private Form currentFormChild;

        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close(); // Đóng form hiện tại nếu có
            }
            currentFormChild = childForm;
            childForm.TopLevel = false; // Biến form thành control con
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền
            childForm.Dock = DockStyle.Fill; // Lấp đầy panel
            panelMain.Controls.Add(childForm); // Thêm vào panel
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // --- CÁC SỰ KIỆN MENU ---

        private void mnDangXuat_Click(object sender, EventArgs e)
        {
            // Mở lại form Login
            FormLogin login = new FormLogin();
            login.Show();
            this.Close(); // Đóng form Main hiện tại (nhưng coi chừng Logic Application.Exit ở FormLogin)
            // Cách an toàn nhất: 
            // this.Hide(); 
            // login.ShowDialog(); 
            // this.Close();
        }

        private void mnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnQLSach_Click(object sender, EventArgs e)
        {
            // Mở FormSach trong Panel của FormMain
            OpenChildForm(new FormSach());
        }
    }
}
