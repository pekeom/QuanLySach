namespace QuanLySach
{
    partial class FormNhaCungCap
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelInput = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenNCC = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaNCC = new System.Windows.Forms.TextBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.dgvNCC = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();

            this.panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNCC)).BeginInit();
            this.SuspendLayout();

            // 1. Panel Input (Màu tối)
            this.panelInput.BackColor = System.Drawing.Color.FromArgb(40, 40, 60);
            this.panelInput.Controls.Add(this.txtEmail);
            this.panelInput.Controls.Add(this.label4);
            this.panelInput.Controls.Add(this.txtSDT);
            this.panelInput.Controls.Add(this.label3);
            this.panelInput.Controls.Add(this.txtDiaChi);
            this.panelInput.Controls.Add(this.label2);
            this.panelInput.Controls.Add(this.txtTenNCC);
            this.panelInput.Controls.Add(this.label1);
            this.panelInput.Controls.Add(this.txtMaNCC);
            this.panelInput.Controls.Add(this.lblMa);
            this.panelInput.Location = new System.Drawing.Point(20, 50);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(840, 150);

            // Style chung Label
            System.Drawing.Color w = System.Drawing.Color.White;
            this.lblMa.AutoSize = true; this.lblMa.ForeColor = w; this.lblMa.Location = new System.Drawing.Point(30, 25); this.lblMa.Text = "Mã NCC:";
            this.txtMaNCC.Location = new System.Drawing.Point(120, 22); this.txtMaNCC.Size = new System.Drawing.Size(100, 22); this.txtMaNCC.ReadOnly = true;

            this.label1.AutoSize = true; this.label1.ForeColor = w; this.label1.Location = new System.Drawing.Point(30, 65); this.label1.Text = "Tên NCC:";
            this.txtTenNCC.Location = new System.Drawing.Point(120, 62); this.txtTenNCC.Size = new System.Drawing.Size(250, 22);

            this.label2.AutoSize = true; this.label2.ForeColor = w; this.label2.Location = new System.Drawing.Point(30, 105); this.label2.Text = "Địa Chỉ:";
            this.txtDiaChi.Location = new System.Drawing.Point(120, 102); this.txtDiaChi.Size = new System.Drawing.Size(250, 22);

            this.label3.AutoSize = true; this.label3.ForeColor = w; this.label3.Location = new System.Drawing.Point(450, 65); this.label3.Text = "SĐT:";
            this.txtSDT.Location = new System.Drawing.Point(520, 62); this.txtSDT.Size = new System.Drawing.Size(200, 22);

            this.label4.AutoSize = true; this.label4.ForeColor = w; this.label4.Location = new System.Drawing.Point(450, 105); this.label4.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(520, 102); this.txtEmail.Size = new System.Drawing.Size(200, 22);

            // 2. Các Nút Chức Năng (Flat Design)
            this.btnThem.BackColor = System.Drawing.Color.SeaGreen; this.btnThem.ForeColor = w; this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Location = new System.Drawing.Point(20, 220); this.btnThem.Size = new System.Drawing.Size(100, 35); this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = System.Drawing.Color.Orange; this.btnSua.ForeColor = w; this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Location = new System.Drawing.Point(140, 220); this.btnSua.Size = new System.Drawing.Size(100, 35); this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.BackColor = System.Drawing.Color.IndianRed; this.btnXoa.ForeColor = w; this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Location = new System.Drawing.Point(260, 220); this.btnXoa.Size = new System.Drawing.Size(100, 35); this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.BackColor = System.Drawing.Color.SteelBlue; this.btnLamMoi.ForeColor = w; this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Location = new System.Drawing.Point(380, 220); this.btnLamMoi.Size = new System.Drawing.Size(100, 35); this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // 3. DataGridView
            this.dgvNCC.Location = new System.Drawing.Point(20, 270);
            this.dgvNCC.Size = new System.Drawing.Size(840, 280);
            this.dgvNCC.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNCC.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNCC.ReadOnly = true;
            this.dgvNCC.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNCC_CellClick);

            // Header Style
            headerStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvNCC.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvNCC.EnableHeadersVisualStyles = false;

            // Title
            this.labelTitle.AutoSize = true; this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(20, 9); this.labelTitle.Text = "QUẢN LÝ NHÀ CUNG CẤP";

            // Form
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 45);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.dgvNCC);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.panelInput);
            this.Name = "FormNhaCungCap";
            this.Text = "Nhà Cung Cấp";
            this.Load += new System.EventHandler(this.FormNhaCungCap_Load);
            this.panelInput.ResumeLayout(false); this.panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNCC)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTenNCC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.DataGridView dgvNCC;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label labelTitle;
    }
}