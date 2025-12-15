using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine; // Thư viện Crystal Report
using CrystalDecisions.Shared;


namespace QuanLySach
{
    public partial class FormInHoaDon : Form
    {
        // Biến chứa báo cáo được truyền từ Form Hóa Đơn sang
        ReportDocument rptDoc = null;

        public FormInHoaDon(ReportDocument doc)
        {
            InitializeComponent();
            this.rptDoc = doc; // Nhận báo cáo
        }


        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            if (rptDoc != null)
            {
                // Hiển thị báo cáo lên Viewer
                crystalReportViewer1.ReportSource = rptDoc;
                crystalReportViewer1.Refresh();
            }
        }
    }
}