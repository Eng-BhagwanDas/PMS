using Microsoft.Reporting.WebForms;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Property_Management_System.Reports
{
    public partial class ReportViewerPaidSurcharge : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                List<Models.Report> paiddetails = new List<Models.Report>();
                DBAccess db = new DBAccess();
                paiddetails = db.GetPaidSurcharge();

                ReportViewer8.LocalReport.ReportPath = Server.MapPath("PaidSurchargeReport.rdlc");
                ReportViewer8.LocalReport.DataSources.Clear();

                ReportViewer8.LocalReport.DataSources.Add
                    (new Microsoft.Reporting.WebForms.ReportDataSource("PaidSurchargeDataSet", paiddetails));
            }
        }

        protected void btnShowMore_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReportViewerDetail_PaidSurcharge.aspx");
        }
    }
}