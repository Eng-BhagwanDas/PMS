using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;

namespace Property_Management_System.Controllers
{
    public class RefundController : Controller
    {

        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;

        DBAccess db = new DBAccess();


        //
        //List All ReFund List
        [HttpGet]
        public ActionResult GetReFundList()
        {

            if (Session["username"] != null)
            {

                List<Refund> refundList = db.GetReFundList();
                return View(refundList);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }




        [HttpGet]
        public ActionResult GetRefundListByProject(int projectId)
        {
            // Call a method to get inventory data based on the project ID
            List<Refund> refundlist = db.GetRefundListByProjectId(projectId);

            // Return the inventory data as JSON
            return Json(refundlist, JsonRequestBehavior.AllowGet);
        }



        // GET: Refund
        public ActionResult RefundInventory(string regNumber)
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
        public ActionResult ReFundInventory(Refund refundInventory)
        {
            string username = Session["username"] as string;
            int result = db.ReFundInventoryAndCancelInventory(refundInventory, username);
            if (result != 0)
            {
                return Json(new { success = true, message = "Refund  successfully." }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Failed to Refund inventory." }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult GetPaidAmountForRegNumber(string regNumber, int CustId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("GetPaidAmountForRegNumberAndCust_Id_Transfer", con))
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

        public ActionResult ReteriveInformationForRegNumber(string regNumber)
        {
            Refund infoRegNumber_Refund = db.ReteriveInformationForRegNumber_ReFund(regNumber);

            return Json(infoRegNumber_Refund, JsonRequestBehavior.AllowGet);
        }


    }
}