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
    public partial class ReportViewer_PaymentDetailsByRegId : System.Web.UI.Page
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
            // Retrieve the value from the TextBox
            string regnumberValue = regnumber.Text; 

            // Trim the value if necessary
            if (!string.IsNullOrWhiteSpace(regnumberValue))
            {
                regnumberValue = regnumberValue.Trim();
            }

            List<PaymentHistory> registrationReport = new List<PaymentHistory>();
            DBAccess db = new DBAccess();
            PaymentHistoryDb paymenthistorydb = new PaymentHistoryDb();
            registrationReport = paymenthistorydb.GetPaymentsForSpecificRegistrationNumberReport(regnumberValue);

            ReportViewerRegPayments.LocalReport.ReportPath = Server.MapPath("PaymentsReportRegistration.rdlc");
            ReportViewerRegPayments.LocalReport.DataSources.Clear();

            ReportViewerRegPayments.LocalReport.DataSources.Add(new Microsoft.Reporting.WebForms.ReportDataSource("DataSetPaymentsRegistration", registrationReport));

            ReportViewerRegPayments.LocalReport.Refresh();
        }


        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindReport();
        }
    }
}