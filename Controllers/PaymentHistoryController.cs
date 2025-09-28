using Property_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using static System.Collections.Specialized.BitVector32;
using System.Configuration;
using System.Security.Cryptography;
using System.Web.Configuration;
using Microsoft.Reporting.WebForms;
using System.IO;
using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing;
using System.Text;
using Property_Management_System.Models.DatabaseAccessLayer;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;

namespace Property_Management_System.Controllers
{
    public class PaymentHistoryController : Controller
    {
        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;
        private PaymentHistoryDb paymenthistorydb = new PaymentHistoryDb();

        DBAccess db = new DBAccess();
        string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;
        Logger log = new Logger();
        string ReportPath = WebConfigurationManager.AppSettings["ReportPath"].ToString();


        //pay surcharge

        [HttpPost]
        public ActionResult PaySurcharge(string regNumber, int surchargeAmount)
        {
            if (Session["username"] != null)
            {
                try
                {
                    string paymentTypeId = WebConfigurationManager.AppSettings["PaymentTypeID"].ToString();
                    int paymentTypeIdInt = Convert.ToInt32(paymentTypeId);

                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        con.Open();

                        // Procedure name   
                        string storedProcedureName = "InsertSurchargeAmountToPaymentHistory";

                        using (SqlCommand cmd = new SqlCommand(storedProcedureName, con))
                        {
                            // Set command type to stored procedure
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Set parameters for the stored procedure
                            cmd.Parameters.AddWithValue("@RegNumber", regNumber);
                            cmd.Parameters.AddWithValue("@Amount", surchargeAmount); // Use surcharge amount here
                            cmd.Parameters.AddWithValue("@SurchargeAmount", -surchargeAmount); // Use surcharge amount here
                            cmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@PaymentType_Id", paymentTypeIdInt);
                            cmd.Parameters.AddWithValue("@AddedBy", Session["username"]);
                            // Execute the stored procedure
                            int result = cmd.ExecuteNonQuery();

                            if (result != 0)
                            {
                                return Json(new { success = true, message = "Surcharge amount successfully paid." });
                            }
                            else
                            {
                                return Json(new { success = false, message = "Payment history record not found or no changes applied." });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exceptions as needed
                    return Json(new { success = false, message = "An error occurred while processing the surcharge payment." });
                }
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }




        // Wave off
        [HttpPost]
        public ActionResult WaveOffAmount(string regNumber, int waveOffAmount)
        {

            if (Session["username"] != null)
            {

                try
                {
                    string PaymentID = WebConfigurationManager.AppSettings["PaymentTypeID"].ToString();

                    int paymenttypeid = Convert.ToInt32(PaymentID);

                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        con.Open();

                        // procedure name   
                        string storedProcedureName = "InsertPaymentHistoryAndRetrieveCustID";

                        using (SqlCommand cmd = new SqlCommand(storedProcedureName, con))
                        {
                            // Set command type to stored procedure
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Set parameters for the stored procedure
                            cmd.Parameters.AddWithValue("@RegNumber", regNumber);
                            cmd.Parameters.AddWithValue("@Surcharge", -waveOffAmount);
                            cmd.Parameters.AddWithValue("@WavedOffDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@PaymentType_Id", paymenttypeid);
                            cmd.Parameters.AddWithValue("@Status", "WavedOff");
                            cmd.Parameters.AddWithValue("@AddedBy", Session["username"]);
                            // Output parameter for retrieving Cust_ID

                            // Execute the stored procedure
                            int result = cmd.ExecuteNonQuery();

                            if (result != 0)
                            {
                                return Json(new { success = true, message = "Wave-off amount successfully applied." });
                            }
                            else
                            {
                                return Json(new { success = false, message = "Payment history record not found or no changes applied." });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exceptions as needed
                    return Json(new { success = false, message = "An error occurred while processing the wave-off amount." });
                }
            }
            else
            {
                return RedirectToAction("Index", "Login");   
            }
        }







        //Add new payment for specific registration number

        public ActionResult AddNewPayment(string regNumber)

        {
            ViewBag.RegNumber = regNumber;
            return View();
        }


        //GETTING Total amount for specific regNumber

        public ActionResult GetTotalAmountForRegNumber(string regNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("TotalAmountForRegNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@regNumber", regNumber);

                        var totalAmount = (int)cmd.ExecuteScalar();
                        return Json(totalAmount, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetTotalAmount: {ex.Message}");
                throw;
            }
        }

     


        //GETTING Paid amount for specific regNumber

        public ActionResult GetPaidAmountForRegNumber(string regNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("GetPaidAmountForRegNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@regNumber", regNumber);

                        var totalpaidAmount = (int)cmd.ExecuteScalar();
                        return Json(totalpaidAmount, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetTotalAmountPaid: {ex.Message}");
                throw;
            }
        }


        //GETTING remaining amount to be paid for specific regNumber

        public ActionResult GetRemainingAmountForRegNumber(string regNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("GetRemainingAmountForRegNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@regNumber", regNumber);

                        var remainingAmountToBePaid = (int)cmd.ExecuteScalar();
                        return Json(remainingAmountToBePaid, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetRemainingAmountToBePaid: {ex.Message}");
                throw;
            }
        }


        //payments for specific reg number and then pay per installment

        public ActionResult PaymentForSpecificRegistration(string regNumber)
        {
            List<PaymentHistory> paymentforspecificregnumber = paymenthistorydb.GetPaymentsForSpecificRegistrationNumber(regNumber);
            return View(paymentforspecificregnumber);
        }

        //reteriving information against specifc regNumber


        public ActionResult ReteriveInformationForRegNumber(string regNumber)
        {
            PaymentHistory infoRegNumberPayment = paymenthistorydb.ReteriveInformationForRegNumber(regNumber);

            return Json(infoRegNumberPayment, JsonRequestBehavior.AllowGet);
        }




        //
        [HttpPost]
        public ActionResult SubmitNewPayment(PaymentHistory paymentHistory)
        {
            return Json(paymenthistorydb.SubmitNewPayment(paymentHistory), JsonRequestBehavior.AllowGet);
          
        }


        //payment History List
        public ActionResult PaymentHistoryList()
        {
            return View();
        }
        
        //Get List of Payment only once per regnumber // total payment
        public ActionResult GetPaymentHistoryList(int projectId)
        {
            // Get the list of payment history records from the database
            List<PaymentHistory> paymentHistoryList = paymenthistorydb.GetPaymentHistoryListFromDatabase(projectId);

            return Json(paymentHistoryList, JsonRequestBehavior.AllowGet);
        }

        //getting payment details for each regnumber
        public ActionResult GetPaymentDetails(string regNumber)
        {
            List<PaymentHistory> paymentDetails = paymenthistorydb.GetPaymentsByRegistrationNumber(regNumber);

            return Json(paymentDetails, JsonRequestBehavior.AllowGet);
        }



        public ActionResult GetCustIdByRegNumber(string regnumber)
        {
            try
            {
                var paymentHistory = paymenthistorydb.GetPaymentInfoByRegistrationByRegNum(regnumber);

                if (paymentHistory != null)
                {
                    return Json(new { success = true, custId = paymentHistory.Cust_ID });
                }
                else
                {
                    return Json(new { success = false, message = "Payment information not found for the specified registration number." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching customer ID." });
            }
        }


        // GET: PaymentHistory
        public ActionResult AddPaymentHistory(string registrationnumber, string name, int amount, DateTime dueDate)
        {
            var paymenthistory = new PaymentHistory();

            if (registrationnumber != null)
            {
                // If regnumber is provided, populate registration with paymenthistory details
                var registration = paymenthistorydb.GetPaymentInfoByRegistrationByRegNum(registrationnumber);

                paymenthistory.AppNumber = registration.AppNumber;
                paymenthistory.Inventory_Id = registration.Inventory_Id;
                paymenthistory.Inventorydetail = registration.Inventorydetail;
                paymenthistory.Cust_ID = registration.Cust_ID;
                paymenthistory.Name = name;
                paymenthistory.Amount = amount;
                paymenthistory.DueDate = dueDate;
                paymenthistory.RegNumber = registrationnumber;


                //List<PaymentType> payemnttypes = paymenthistorydb.GetPaymentTypesFromDatabase();
                //ViewBag.PaymentTypes = new SelectList(payemnttypes, "PaymentType_Id", "PaymentType_Name");

                // Filter inventories based on CategoryId and TypeId
                //ViewBag.Inventories = new SelectList(registrationDb.ListAllInventoryForDropdown(booking.CategoryId, booking.TypeId), "Value", "Text");
            }
            //else
            //{

            //}

            return View(paymenthistory);
        }


        [HttpPost]
        public ActionResult AddPaymentHistory(PaymentHistory paymentHistory)
        {

            if (ModelState.IsValid)
            {
                string username = Session["username"] as string;
                int result = paymenthistorydb.AddPaymentToPaymentHistory(paymentHistory, username);

                if(result != 0)
                {
                    List<PaymentHistory> printpayment = paymenthistorydb.GetPaymentDetailsByDueDateAndRegnumberForPrint(paymentHistory);

                    printpayment[0].TotalAmount = db.GetTotalAmountRegNumber(paymentHistory.RegNumber);
                    printpayment[0].PaidAmount = db.GetPaidAmountForRegNumber(paymentHistory.RegNumber);
                    printpayment[0].RemainingAmount = db.GetRemainingAmountForRegNumber(paymentHistory.RegNumber);
                    printpayment[0].PrintDate = DateTime.Now;
                    printpayment[0].Paidby = Session["username"] as string;

                    string rootPath = AppDomain.CurrentDomain.BaseDirectory;
                    string fileName = $"{paymentHistory.RegNumber}_{paymentHistory.DueDate:yyyyMMdd}_attachment.pdf";
                    string filePath = Path.Combine(rootPath, "EmailAttachments", fileName);

                    SaveReportAsPdf(printpayment, rootPath, filePath);

                    CustomerDb customerDb = new CustomerDb();
                    Customer customer = customerDb.GetcustomerById(paymentHistory.Cust_ID);



                    string email = customer.Cust_Email;
                    string body = "Dear " + customer.Cust_Fname + ' ' + customer.Cust_Lname + " you have successfully Paid Installment";
                    string subject = "New Payment";


                    db.SendEmail(email, subject, body, filePath);

                    TempData["SuccessMessage"] = "Payment Added successfully!";
                    return RedirectToAction("ListAllRegistrations", "Registration");
                }
                else if(result == 0)
                {
                    TempData["ErrorMessage"] = "Error Occured While Saving Payment";
                    return RedirectToAction("ListAllRegistrations", "Registration");
                }
            }

            List<PaymentType> payemnttypes = paymenthistorydb.GetPaymentTypesFromDatabase();
            ViewBag.PaymentTypes = new SelectList(payemnttypes, "PaymentType_Id", "PaymentType_Name");

           

            return View(paymentHistory);
        }


        private void SaveReportAsPdf(List<PaymentHistory> printpayment, string rootPath, string filePath)
        {
            using (ReportViewer reportViewer = new ReportViewer())
            {
                string reportPath = Path.Combine(rootPath, "Reports", "PaymentHistoryReport.rdlc");
                reportViewer.LocalReport.ReportPath = reportPath;
                reportViewer.LocalReport.DataSources.Add(new ReportDataSource("PaymentDataSet", printpayment));

                byte[] bytes = reportViewer.LocalReport.Render("PDF");
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    fs.Write(bytes, 0, bytes.Length);
                }
            }
        }

        //print paid payment receipt
        public ActionResult Print_Report(PaymentHistory paymentHistory)
        {
            
            log.LogCreation("Entering Method Print_Report", "Info");
            try
            {
                log.LogCreation("Entered try block print report action", "Info");
                List<PaymentHistory> printpayment = paymenthistorydb.GetPaymentDetailsByDueDateAndRegnumberForPrint(paymentHistory);

                printpayment[0].TotalAmount = db.GetTotalAmountRegNumber(paymentHistory.RegNumber);
                printpayment[0].PaidAmount = db.GetPaidAmountForRegNumber(paymentHistory.RegNumber);
                printpayment[0].RemainingAmount = db.GetRemainingAmountForRegNumber(paymentHistory.RegNumber);
                printpayment[0].PrintDate = DateTime.Now;
                printpayment[0].Paidby = Session["username"] as string;

                log.LogCreation("Generated payment details for printing", "Info");


                Response.Redirect($"~/Reports/ReportViewerPrintPaymentSlip.aspx?RegNumber={printpayment[0].RegNumber}&DueDate={printpayment[0].DueDate}");

                
            }
            catch (Exception ex)
            {
                log.LogCreation($"An error occurred: {ex.Message}", "Error");
            }

            log.LogCreation("Redirecting to Index action of HomeController", "Info");
            return RedirectToAction("Index", "Home");
        }


        //print payment challan to be paid
        public ActionResult Print_Challan(PaymentHistory paymentHistory)
        {
            
            log.LogCreation("Entering Method Print_Challan", "Info");
            try
            {
                log.LogCreation("Entered try block print challan action", "Info");
                List<PaymentHistory> printpayment = paymenthistorydb.GetPaymentDetailsByDueDateAndRegnumberForPrintChallan(paymentHistory);

                printpayment[0].TotalAmount = db.GetTotalAmountRegNumber(paymentHistory.RegNumber);
                printpayment[0].PaidAmount = db.GetPaidAmountForRegNumber(paymentHistory.RegNumber);
                printpayment[0].RemainingAmount = db.GetRemainingAmountForRegNumber(paymentHistory.RegNumber);
                printpayment[0].PrintDate = DateTime.Now;
                printpayment[0].Paidby = Session["username"] as string;

                log.LogCreation("Generated payment details for printing challan", "Info");


                Response.Redirect($"~/Reports/ReportViewerPrintPaymentChallan.aspx?RegNumber={printpayment[0].RegNumber}&DueDate={printpayment[0].DueDate}");

                
            }
            catch (Exception ex)
            {
                log.LogCreation($"An error occurred: {ex.Message}", "Error");
            }

            log.LogCreation("Redirecting to Index action of HomeController", "Info");
            return RedirectToAction("Index", "Home");
        }


        //surcharge print /**********************************TODO******************************************************
        public ActionResult Print_ReportSurcharge(PaymentHistory paymentHistory)
        {
            List<PaymentHistory> printpayment = paymenthistorydb.GetPaymentDetailsRegnumberForSurchargePrint(paymentHistory);

            printpayment[0].TotalAmount = db.GetTotalAmountRegNumber(paymentHistory.RegNumber);
            printpayment[0].PaidAmount = db.GetPaidAmountForRegNumber(paymentHistory.RegNumber);
            printpayment[0].RemainingAmount = db.GetRemainingAmountForRegNumber(paymentHistory.RegNumber);
            printpayment[0].PrintDate = DateTime.Now;
            printpayment[0].Paidby = Session["username"] as string;
            //byte[] reportBytes = GeneratePaymentReport(printpayment);
            printreport(printpayment);

            string referrer = Request.UrlReferrer?.AbsolutePath;
            if (!string.IsNullOrEmpty(referrer))
            {
                return Redirect($"{referrer}?regNumber={paymentHistory.RegNumber}");
            }
            return RedirectToAction("Index", "Home");
        }


        public void printreport(List<PaymentHistory> printpayment)
        {
            log.LogCreation("Entered print report method ", "Info");
            var report = new LocalReport();
            report.DataSources.Add(new ReportDataSource("PaymentDataSet", printpayment));
            report.ReportPath = ReportPath+"PaymentHistoryReport.rdlc";
            log.LogCreation("report generated" + report.ReportPath, "Info");
            PrintToPrinter(report);
        }

        public void PrintToPrinter(LocalReport report)
        {
            Export(report);
        }



        public void Export(LocalReport report, bool print = true)
        {
            log.LogCreation("Entered Export method ", "Info");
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
            report.Render("Image", deviceInfo, CreateStream, out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print();
            }
        }


        public void Print()
        {
            log.LogCreation("Entered Print method ", "Info");
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                log.LogCreation("Entered else Block ", "Info");
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                log.LogCreation("Printing the Document", "Info");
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


        //public byte[] GeneratePaymentReport(List<PaymentHistory> paymentHistoryData)
        //{
        //    var localReport = new LocalReport();
        //    localReport.ReportPath = Server.MapPath("~/Reports/PaymentHistoryReport.rdlc");

        //    var reportDataSource = new ReportDataSource("PaymentHistoryDataSet", paymentHistoryData);
        //    localReport.DataSources.Add(reportDataSource);

        //    string reportType = "PDF";
        //    string mimeType;
        //    string encoding;
        //    string fileNameExtension;

        //    string[] streams;
        //    Warning[] warnings;

        //    byte[] renderedBytes;

        //    renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

        //    return renderedBytes;
        //}



    }
}