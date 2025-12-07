namespace QuanLySach
{
    partial class FormSach
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbThongTin = new System.Windows.Forms.GroupBox();
            this.cmbLoaiSach = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtGiaBan = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTacGia = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaSach = new System.Windows.Forms.TextBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.dgvSach = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            // --- CÁC CONTROL MỚI THÊM ---
            this.labelTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnXuatExcel = new System.Windows.Forms.Button();

            this.gbThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).BeginInit();
            this.SuspendLayout();

            // gbThongTin (Giữ nguyên)
            this.gbThongTin.Controls.Add(this.cmbLoaiSach);
            this.gbThongTin.Controls.Add(this.label5);
            this.gbThongTin.Controls.Add(this.txtGiaBan);
            this.gbThongTin.Controls.Add(this.label4);
            this.gbThongTin.Controls.Add(this.txtSoLuong);
            this.gbThongTin.Controls.Add(this.label3);
            this.gbThongTin.Controls.Add(this.txtTacGia);
            this.gbThongTin.Controls.Add(this.label2);
            this.gbThongTin.Controls.Add(this.txtTenSach);
            this.gbThongTin.Controls.Add(this.label1);
            this.gbThongTin.Controls.Add(this.txtMaSach);
            this.gbThongTin.Controls.Add(this.lblMa);
            this.gbThongTin.Location = new System.Drawing.Point(12, 12);
            this.gbThongTin.Name = "gbThongTin";
            this.gbThongTin.Size = new System.Drawing.Size(776, 150);
            this.gbThongTin.TabIndex = 0;
            this.gbThongTin.TabStop = false;
            this.gbThongTin.Text = "Thông tin sách";

            // Các Label và TextBox cũ (Giữ nguyên vị trí)
            this.lblMa.AutoSize = true; this.lblMa.Location = new System.Drawing.Point(20, 30); this.lblMa.Text = "Mã Sách:";
            this.txtMaSach.Location = new System.Drawing.Point(100, 27); this.txtMaSach.Size = new System.Drawing.Size(100, 22); this.txtMaSach.ReadOnly = true;
            this.label1.AutoSize = true; this.label1.Location = new System.Drawing.Point(20, 70); this.label1.Text = "Tên Sách:";
            this.txtTenSach.Location = new System.Drawing.Point(100, 67); this.txtTenSach.Size = new System.Drawing.Size(250, 22);
            this.label2.AutoSize = true; this.label2.Location = new System.Drawing.Point(20, 110); this.label2.Text = "Tác Giả:";
            this.txtTacGia.Location = new System.Drawing.Point(100, 107); this.txtTacGia.Size = new System.Drawing.Size(250, 22);
            this.label3.AutoSize = true; this.label3.Location = new System.Drawing.Point(400, 30); this.label3.Text = "Số Lượng:";
            this.txtSoLuong.Location = new System.Drawing.Point(480, 27); this.txtSoLuong.Size = new System.Drawing.Size(100, 22);
            this.label4.AutoSize = true; this.label4.Location = new System.Drawing.Point(400, 70); this.label4.Text = "Đơn Giá:";
            this.txtGiaBan.Location = new System.Drawing.Point(480, 67); this.txtGiaBan.Size = new System.Drawing.Size(150, 22);
            this.label5.AutoSize = true; this.label5.Location = new System.Drawing.Point(400, 110); this.label5.Text = "Loại Sách:";
            this.cmbLoaiSach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoaiSach.FormattingEnabled = true;
            this.cmbLoaiSach.Location = new System.Drawing.Point(480, 107);
            this.cmbLoaiSach.Size = new System.Drawing.Size(150, 24);

            // --- PHẦN TÌM KIẾM MỚI ---
            this.labelTimKiem.AutoSize = true;
            this.labelTimKiem.Location = new System.Drawing.Point(12, 190);
            this.labelTimKiem.Text = "Tìm kiếm tên sách:";

            this.txtTimKiem.Location = new System.Drawing.Point(140, 187);
            this.txtTimKiem.Size = new System.Drawing.Size(250, 22);
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged); // Sự kiện gõ phím

            // DataGridView
            this.dgvSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSach.Location = new System.Drawing.Point(12, 230); // Dời xuống 1 chút
            this.dgvSach.Name = "dgvSach";
            this.dgvSach.RowHeadersWidth = 51;
            this.dgvSach.RowTemplate.Height = 24;
            this.dgvSach.Size = new System.Drawing.Size(776, 208);
            this.dgvSach.ReadOnly = true;
            this.dgvSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSach_CellClick);

            // Các Button Chức Năng (Dời vị trí cho đẹp)
            this.btnThem.Location = new System.Drawing.Point(420, 183); this.btnThem.Text = "Thêm"; this.btnThem.Size = new System.Drawing.Size(80, 30);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Location = new System.Drawing.Point(510, 183); this.btnSua.Text = "Sửa"; this.btnSua.Size = new System.Drawing.Size(80, 30);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new System.Drawing.Point(600, 183); this.btnXoa.Text = "Xóa"; this.btnXoa.Size = new System.Drawing.Size(80, 30);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new System.Drawing.Point(690, 183); this.btnLamMoi.Text = "Làm Mới"; this.btnLamMoi.Size = new System.Drawing.Size(80, 30);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // --- NÚT EXCEL MỚI ---
            this.btnXuatExcel.Location = new System.Drawing.Point(650, 100); // Góc phải trên
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.Size = new System.Drawing.Size(100, 30);
            this.btnXuatExcel.BackColor = System.Drawing.Color.LightGreen;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            this.gbThongTin.Controls.Add(this.btnXuatExcel); 
            //this.Controls.Add(this.btnXuatExcel); // Thêm nút vào GroupBox

            // FormSach
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.labelTimKiem);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvSach);
            this.Controls.Add(this.gbThongTin);
            this.Name = "FormSach";
            this.Text = "Quản Lý Kho Sách";
            this.Load += new System.EventHandler(this.FormSach_Load);
            this.gbThongTin.ResumeLayout(false);
            this.gbThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox gbThongTin;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTacGia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.ComboBox cmbLoaiSach;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvSach;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        // Khai báo biến mới
        private System.Windows.Forms.Label labelTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnXuatExcel;
    }
}