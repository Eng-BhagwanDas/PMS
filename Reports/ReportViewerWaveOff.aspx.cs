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
    public partial class ReportViewerWaveOff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Models.Report> WAVEoFF = new List<Models.Report>();
                DBAccess db = new DBAccess();
                WAVEoFF = db.GetTotalWaveOffAmount();

                ReportViewer5.LocalReport.ReportPath = Server.MapPath("WaveOffReport.rdlc");
                ReportViewer5.LocalReport.DataSources.Clear();

                ReportViewer5.LocalReport.DataSources.Add
                    (new Microsoft.Reporting.WebForms.ReportDataSource("WaveOffDataSet", WAVEoFF));

            }
        }


        protected void btnShowMore_Click(object sender, EventArgs e)
        {
            Response.Redirect("WaveOffDetailedReport.aspx");
        }
    }
}