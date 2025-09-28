using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;

namespace Property_Management_System.Reports
{
    public partial class ReportViewerRegistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindReport();
            }
        }

        private void BindReport()
        {
            DateTime? startDate = null;
            DateTime? endDate = null;
            bool activeFilter = chkActiveFilter.Checked; 

            if (!string.IsNullOrWhiteSpace(startDateTextBox.Text))
            {
                startDate = DateTime.Parse(startDateTextBox.Text);
            }

            if (!string.IsNullOrWhiteSpace(endDateTextBox.Text))
            {
                endDate = DateTime.Parse(endDateTextBox.Text);
            }

            List<Models.Report> registrationReport = new List<Models.Report>();
            DBAccess db = new DBAccess();

            registrationReport = db.GetRegistrationReport(startDate, endDate, activeFilter);

            ReportViewer4.LocalReport.ReportPath = Server.MapPath("RegistrationPrintReport.rdlc");
            ReportViewer4.LocalReport.DataSources.Clear();

            ReportViewer4.LocalReport.DataSources.Add(new Microsoft.Reporting.WebForms.ReportDataSource("RegistrationDataSet", registrationReport));

            ReportViewer4.LocalReport.Refresh();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindReport();
        }

    }
}
