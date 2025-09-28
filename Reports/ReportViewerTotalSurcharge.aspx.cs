using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Property_Management_System.Reports
{
    public partial class ReportViewerTotalSurcharge : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                bool applyFilter = false;

                List<Report> report = new List<Report>();
                DBAccess db = new DBAccess();

                report = db.GetTotalSurchargeByRegNumber(applyFilter);

                ReportViewer3.LocalReport.ReportPath = Server.MapPath("TotalSurchargeReport.rdlc");
                ReportViewer3.LocalReport.DataSources.Clear();

                ReportViewer3.LocalReport.DataSources.Add(new Microsoft.Reporting.WebForms.ReportDataSource("TotalSurcharge", report));
            }
        }

        protected void chkShowNonZeroSurcharge_CheckedChanged(object sender, EventArgs e)
        {
            // Update the applyFilter value based on the checkbox state
            bool applyFilter = chkShowNonZeroSurcharge.Checked;

            List<Report> report = new List<Report>();
            DBAccess db = new DBAccess();

            report = db.GetTotalSurchargeByRegNumber(applyFilter);

            ReportViewer3.LocalReport.ReportPath = Server.MapPath("TotalSurchargeReport.rdlc");
            ReportViewer3.LocalReport.DataSources.Clear();

            ReportViewer3.LocalReport.DataSources.Add(new Microsoft.Reporting.WebForms.ReportDataSource("TotalSurcharge", report));
        }
    }
}
