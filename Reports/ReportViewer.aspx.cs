using Property_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Property_Management_System.Reports
{
    public partial class ReportViewer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                List<Customer> customers = new List<Customer>();
                CustomerDb db = new CustomerDb();

                customers = db.ListAllCustomers();

                ReportViewer1.LocalReport.ReportPath=Server.MapPath("CustomerReport.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();

                ReportViewer1.LocalReport.DataSources.Add
                    (new Microsoft.Reporting.WebForms.ReportDataSource("CustDataSet", customers));

            }

        }
    }
}