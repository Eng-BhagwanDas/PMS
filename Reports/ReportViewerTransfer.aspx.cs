using Microsoft.Reporting.WebForms;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace Property_Management_System.Reports
{
    public partial class ReportViewerTransfer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Transfer> transferList = new List<Transfer>();
                DBAccess db = new DBAccess();
                transferList = db.GetTransferDetailsById_Print(8);


                foreach (var transfer in transferList)
                {
                    transfer.Transfer_From_Profile_Path = @"C:\Property Management System\Property Management System\Uploads\99008\" + transfer.Transfer_From_Profile_Name + ".jpg";
                    transfer.Transfer_To_Profile_Path = "C:/Property Management System/Property Management System/Uploads/" + transfer.Transfer_To + '/' + transfer.Transfer_To_Profile_Name;
                }



                ReportDataSource reportDataSource = new ReportDataSource("TransferDataSet", transferList);

                
                ReportViewer2.LocalReport.ReportPath = Server.MapPath("PrintTransferReport.rdlc");

               
                ReportViewer2.LocalReport.DataSources.Clear();

                
                ReportViewer2.LocalReport.DataSources.Add(reportDataSource);

            
                ReportViewer2.LocalReport.EnableExternalImages = true;

               
                ReportViewer2.LocalReport.Refresh();
            }
        }
    }
}
