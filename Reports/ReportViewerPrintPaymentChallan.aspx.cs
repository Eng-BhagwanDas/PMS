using Microsoft.Reporting.WebForms;
using Property_Management_System.Models.DatabaseAccessLayer;
using Property_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Property_Management_System.Reports
{
    public partial class ReportViewerPrintPaymentChallan : System.Web.UI.Page
    {
        PaymentHistoryDb PaymentHistoryDb = new PaymentHistoryDb();
        DBAccess db = new DBAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Retrieve parameters from the query string
                string RegNumber = Request.QueryString["RegNumber"];
                string DueDateString = Request.QueryString["DueDate"];

                // Create a new PaymentHistory instance and set its properties
                PaymentHistory paymentHistory = new PaymentHistory
                {
                    RegNumber = RegNumber
                };

                // parse DueDateString to DateTime
                if (DateTime.TryParse(DueDateString, out DateTime dueDate))
                {
                    paymentHistory.DueDate = dueDate;
                }
                else
                {

                }

                List<PaymentHistory> printpayment = PaymentHistoryDb.GetPaymentDetailsByDueDateAndRegnumberForPrintChallan(paymentHistory);
                printpayment[0].TotalAmount = db.GetTotalAmountRegNumber(paymentHistory.RegNumber);
                printpayment[0].PaidAmount = db.GetPaidAmountForRegNumber(paymentHistory.RegNumber);
                printpayment[0].RemainingAmount = db.GetRemainingAmountForRegNumber(paymentHistory.RegNumber);
                printpayment[0].PrintDate = DateTime.Now;
                printpayment[0].Paidby = Session["username"] as string;


                ReportViewerPrintChallan.LocalReport.ReportPath = Server.MapPath("PaymentChallanReport.rdlc");
                ReportViewerPrintChallan.LocalReport.DataSources.Clear();

                ReportViewerPrintChallan.LocalReport.DataSources.Add
                    (new Microsoft.Reporting.WebForms.ReportDataSource("PaymentDataSet", printpayment));
            }
        }

    }
}