using Property_Management_System.Models.DatabaseAccessLayer;
using Property_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Property_Management_System.Controllers
{
    public class PaymentScheduleController : Controller
    {
        DBAccess db = new DBAccess();


        //List All WALLET List
        [HttpGet]
        public ActionResult ScheduleList()
        {

            if (Session["username"] != null)
            {
                List<CreateSchedule> schedule = db.GetScheduleList();

                return View(schedule);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }


        [HttpGet]
        public ActionResult GetPaymentTypes()
        {

            var paymentTypes = db.GetPaymentTypesFromDatabase();


            return Json(paymentTypes, JsonRequestBehavior.AllowGet);
        }



        // GET: PaymentSchedule

        public ActionResult AddPaymentSchedule()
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
        public JsonResult AddPaymentSchedule(PaymentScheduleCommon paymentScheduleCommon)
        {
            string ScheduleNumber = db.GenerateScheuleNumber();
            return Json(db.InsertPaymentSchedule(paymentScheduleCommon, ScheduleNumber), JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult DeleteSchedule(string id)
        {
            try
            {
                // Save changes to the database
                int result = db.DeactivateScheduleStatus(id);

                if (result == 1)
                {
                    return Json(new { success = true, message = "User deactivated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Unable to deactivate user" });
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error deactivating user: {ex.Message}");

                return Json(new { success = false, message = "An error occurred while deactivating the user" });
            }
        }


    }
}
