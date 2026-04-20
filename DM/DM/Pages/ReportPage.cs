using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;

namespace DM.Pages
{
    public partial class ReportPage : DevExpress.XtraEditors.XtraUserControl
    {
        public ReportPage()
        {
            InitializeComponent();
        }

        private void btn_supplierreport_Click(object sender, EventArgs e)
        {
            DM.Report.SupplierReport report = new Report.SupplierReport();
            ReportPrintTool reportPrint = new ReportPrintTool(report);
            reportPrint.ShowPreview();
        }

        private void btn_customerreport_Click(object sender, EventArgs e)
        {
            DM.Report.CustomerReport report = new Report.CustomerReport();
            ReportPrintTool reportPrint = new ReportPrintTool(report);
            reportPrint.ShowPreview();
        }
    }
}
