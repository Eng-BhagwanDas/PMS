using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace Property_Management_System.Controllers
{
    public class WalletDetailsController : Controller
    {

        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;

        DBAccess db = new DBAccess();





        
        //List All WALLET List
        [HttpGet]
        public ActionResult WalletList()
        {
            if (Session["username"] != null)
            {

                List<Wallet> walletList = db.GetWalletList();
                return View(walletList);
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }



        // GET: Wallet/AddAmountToWallet
        public ActionResult AddAmountToWallet()
        {
            if (Session["username"] != null)
            {
                return View();
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }




        
        [HttpPost]
        public ActionResult AddAmountToWallet(WalletDetails walletdetails)
        {

            int result = db.AddNewPaymentToWallet(walletdetails);
            if (result != 0)
            {
                return Json(new { success = true, message = "Amount added successfully." }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Failed to add amount." }, JsonRequestBehavior.AllowGet);
            }

        }

        //[HttpPost]
        //public ActionResult GetWalletAmount(int custId)
        //{
        //    return Json(db.GetWalletAmountByCustID(custId), JsonRequestBehavior.AllowGet);
        //}


        public int GetWalletAmountByCustID(int custId)
        {
            int result = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand paymentCommand = new SqlCommand("GetWalletAmountByCustID", con);
                    paymentCommand.CommandType = CommandType.StoredProcedure;
                    paymentCommand.Parameters.AddWithValue("@Cust_ID", custId);

                    result = paymentCommand.ExecuteNonQuery();
                }
            }

            catch (Exception ex)
            {

                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return result;
        }

        public ActionResult GetWalletAmount(int custId)
        {
            try
            {
                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        con.Open();
                        SqlCommand paymentCommand = new SqlCommand("GetWalletAmountByCustID", con);
                        paymentCommand.CommandType = CommandType.StoredProcedure;
                        paymentCommand.Parameters.AddWithValue("@Cust_ID", custId);

                        var walletAmount = (int)paymentCommand.ExecuteScalar();
                         return Json(walletAmount, JsonRequestBehavior.AllowGet);
                    }
                    
                
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in Wallet Amount: {ex.Message}");
                throw;
            }
        }
    }
}