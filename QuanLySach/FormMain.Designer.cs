namespace QuanLySach
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnQuanLy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnQLSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnQLLoaiSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnQLHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.panelMain = new System.Windows.Forms.Panel();

            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            // MenuStrip
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnHeThong,
            this.mnQuanLy});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            // Menu Hệ Thống
            this.mnHeThong.Text = "Hệ thống";
            this.mnHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnDangXuat,
            this.mnThoat});

            this.mnDangXuat.Text = "Đăng xuất";
            this.mnDangXuat.Click += new System.EventHandler(this.mnDangXuat_Click);

            this.mnThoat.Text = "Thoát";
            this.mnThoat.Click += new System.EventHandler(this.mnThoat_Click);

            // Menu Quản Lý
            this.mnQuanLy.Text = "Quản lý";
            this.mnQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnQLSach,
            this.mnQLLoaiSach,
            this.mnQLHoaDon});

            this.mnQLSach.Text = "Sách";
            this.mnQLSach.Click += new System.EventHandler(this.mnQLSach_Click);

            this.mnQLLoaiSach.Text = "Loại Sách";
            this.mnQLHoaDon.Text = "Hóa Đơn Bán";

            // Panel Main
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 28);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(800, 422);
            this.panelMain.TabIndex = 1;
            // Background Image nếu thích
            // this.panelMain.BackgroundImage = Image.FromFile("duong_dan_anh.jpg"); 

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMain";
            this.Text = "Phần Mềm Quản Lý Sách";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized; // Mở toàn màn hình
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnThoat;
        private System.Windows.Forms.ToolStripMenuItem mnQuanLy;
        private System.Windows.Forms.ToolStripMenuItem mnQLSach;
        private System.Windows.Forms.ToolStripMenuItem mnQLLoaiSach;
        private System.Windows.Forms.ToolStripMenuItem mnQLHoaDon;
        private System.Windows.Forms.Panel panelMain;
    }
}