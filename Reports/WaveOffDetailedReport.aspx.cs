using Microsoft.Reporting.WebForms;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Property_Management_System.Reports
{
    public partial class WaveOffDetailedReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DetailedReport();

            }
        }


        private void DetailedReport()
        {

            DateTime? startDate = null;
            DateTime? endDate = null;

            if (!string.IsNullOrWhiteSpace(startDateTextBox.Text))
            {
                startDate = DateTime.Parse(startDateTextBox.Text);
            }

            if (!string.IsNullOrWhiteSpace(endDateTextBox.Text))
            {
                endDate = DateTime.Parse(endDateTextBox.Text);
                // Check for nullability and set the time to the end of the day (23:59:59)
                if (endDate != null)
                {
                    endDate = endDate.Value.Date.AddDays(1).AddTicks(-1);
                }
            }





            List<Models.Report> waveoffdetails = new List<Models.Report>();
            DBAccess db = new DBAccess();
            waveoffdetails = db.GetDetailedWaveOff(startDate, endDate);

            ReportViewer6.LocalReport.ReportPath = Server.MapPath("WavedOffDetailReport.rdlc");
            ReportViewer6.LocalReport.DataSources.Clear();

            ReportViewer6.LocalReport.DataSources.Add
                (new Microsoft.Reporting.WebForms.ReportDataSource("DetailedWaveOffDataSet", waveoffdetails));
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            DetailedReport();
        }

        protected void btnShowLess_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReportViewerWaveOff.aspx");
        }

    }
}