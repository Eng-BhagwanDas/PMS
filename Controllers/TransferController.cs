using Microsoft.Reporting.WebForms;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Configuration;

namespace Property_Management_System.Controllers
{
    public class TransferController : Controller
    {
        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;
        string ReportPath = WebConfigurationManager.AppSettings["ReportPath"].ToString();
        DBAccess db = new DBAccess();


        //Transfer Details
        [HttpGet]
        public ActionResult TransferDetails(int Transfer_Id)
        {
            if (Session["username"] != null)
            {
                ViewBag.transferId = Transfer_Id;
                return View();
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        // Transfer Details
        [HttpPost]
        public ActionResult Transfer_Details(int transferId)
        {
            Transfer transferDetails = db.GetTransferDetailsById(transferId);

            if (transferDetails != null)
            {
                return Json(new
                {
                    success = true,
                    Transfer_From = transferDetails.Transfer_From_Name,
                    Transfer_From_Id = transferDetails.Transfer_From,
                    Transfer_To = transferDetails.Transfer_To_Name,
                    Transfer_To_Id = transferDetails.Transfer_To,
                    Transfer_Fee = transferDetails.Transfer_Fee,
                    Transfer_Date = transferDetails.Transfer_Date.ToString("yyyy-MM-dd"),
                    Transfer_From_Profile_Path = transferDetails.Transfer_From_Profile_Path,
                    Transfer_From_Profile_Name  = transferDetails.Transfer_From_Profile_Name,
                    Transfer_To_Profile_Name = transferDetails.Transfer_To_Profile_Name
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Failed to retrieve transfer details." }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        public ActionResult Transfer_Print(int transferId)
        {
            List<Transfer> transferDetails = db.GetTransferDetailsById_Print(transferId);

            printreport(transferDetails);

            string referrer = Request.UrlReferrer?.AbsolutePath;
            if (!string.IsNullOrEmpty(referrer))
            {
                return Redirect($"{referrer}?Transfer_Id={transferId}");
            }
            return RedirectToAction("Index", "Home");
        }



        //List All Transfers List
        [HttpGet]
        public ActionResult GetTransferList()
        {
            if (Session["username"] != null)
            {

                List<Transfer> transferList = db.GetTransferList();
                return View(transferList);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }




        [HttpGet]
        public ActionResult GetTransferListByProject(int projectId)
        {
            // Call a method to get inventory data based on the project ID
            List<Transfer> transferlist = db.GetTransferListByProject(projectId);

            // Return the inventory data as JSON
            return Json(transferlist, JsonRequestBehavior.AllowGet);
        }



        // GET: Transfer
        public ActionResult TransferInventory(string regNumber)
        {
            if (Session["username"] != null)
            {
                ViewBag.RegNumber = regNumber;
                return View();
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }



        [HttpPost]
        public ActionResult TransferInventory(Transfer transferInventory)
        {

            int result = db.TransferInventoryToOtherCustomer(transferInventory);
            if (result != 0)
            {
                return Json(new { success = true, message = "Inventory Transfered successfully." }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Failed to Transfer inventory." }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult ReteriveInformationForRegNumber(string regNumber)
        {
            Transfer infoRegNumber_Transfer = db.ReteriveInformationForRegNumber_Transfer(regNumber);

            return Json(infoRegNumber_Transfer, JsonRequestBehavior.AllowGet);
        }

        public void printreport(List<Transfer> printtransfer)
        {
            var report = new LocalReport();
            report.DataSources.Add(new ReportDataSource("TransferDataSet", printtransfer));
            report.ReportPath = ReportPath + "PrintTransferReport.rdlc";

            PrintToPrinter(report);
        }

        public void PrintToPrinter(LocalReport report)
        {
            Export(report);
        }



        public static void Export(LocalReport report, bool print = true)
        {
            string deviceInfo =
             @"<DeviceInfo>
                <OutputFormat>EMF</OutputFormat>
                <PageWidth>8in</PageWidth>
                <PageHeight>11in</PageHeight>
                <MarginTop>0in</MarginTop>
                <MarginLeft>0.1in</MarginLeft>
                <MarginRight>0.1in</MarginRight>
                <MarginBottom>0in</MarginBottom>
            </DeviceInfo>";
            Warning[] warnings;
            m_streams = new List<Stream>();
            report.EnableExternalImages = true;
            report.Render("Image", deviceInfo, CreateStream, out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print();
            }
        }


        public static void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }

        public static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }

        public static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public static void DisposePrint()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }


    }
}