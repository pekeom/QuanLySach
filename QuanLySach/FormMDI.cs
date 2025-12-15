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
    public partial class FormMDI : Form
    {
        // Biến để lưu form con đang mở
        private Form currentChildForm;
        private Button currentButton; // Lưu nút đang được chọn để đổi màu

        public FormMDI()
        {
            InitializeComponent();
            // Bỏ thanh tiêu đề mặc định của Windows nếu muốn giao diện phẳng hoàn toàn (Tùy chọn)
            // this.Text = string.Empty;
            // this.ControlBox = false; 
        }

        // --- HÀM 1: Mở Form con vào trong Panel ---
        private void OpenChildForm(Form childForm, object btnSender)
        {
            // Nếu có form cũ đang mở thì đóng lại
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }

            // Highlight nút đang bấm
            ActivateButton(btnSender);

            currentChildForm = childForm;

            // Thiết lập để Form con hiển thị như một Control
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền form con
            childForm.Dock = DockStyle.Fill; // Lấp đầy panelDesktop

            // Thêm form con vào panelDesktop
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;

            // Đưa form con lên trên cùng (trên ảnh nền)
            childForm.BringToFront();
            childForm.Show();

            // Cập nhật tiêu đề trên thanh TitleBar (nếu bạn có Label tên lblTitle)
            // lblTitle.Text = childForm.Text;
        }

        // --- HÀM 2: Hiệu ứng đổi màu nút khi bấm (UX/UI) ---
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                // Trả màu nút cũ về bình thường
                if (currentButton != null)
                {
                    currentButton.BackColor = Color.FromArgb(30, 30, 45); // Màu gốc của Sidebar
                    currentButton.ForeColor = Color.White;
                }

                // Đổi màu nút mới được bấm
                currentButton = (Button)btnSender;
                currentButton.BackColor = Color.FromArgb(0, 150, 136); // Màu xanh nổi bật
                currentButton.ForeColor = Color.White;
            }
        }

        // --- HÀM 3: Nút Trang chủ (Để quay về ảnh nền) ---
        // Bạn hãy tạo 1 PictureBox Logo ở góc trái trên, double click vào nó để tạo sự kiện này
        private void btnHome_Click(object sender, EventArgs e)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close(); // Đóng form con
            }
            if (currentButton != null)
            {
                // Reset màu nút
                currentButton.BackColor = Color.FromArgb(30, 30, 45);
            }
            // Khi đóng form con, PanelDesktop sẽ lộ ra Ảnh Nền (BackgroundImage) của nó
        }

        // --- CÁC SỰ KIỆN CLICK MENU (Gắn vào các nút bạn đã kéo thả) ---

        private void btnSach_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormSach(), sender);
        }

        

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new FormHoaDon(), sender);
            MessageBox.Show("Chức năng đang phát triển");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormLoaiSach(), sender);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormPhieuNhap(), sender);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormNhaCungCap(), sender);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormHoaDon(), sender);
        }
    }
}
