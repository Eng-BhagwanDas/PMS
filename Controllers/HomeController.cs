using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Web.Mvc;

namespace Property_Management_System.Controllers
{
    public class HomeController : Controller
    {
        DBAccess db = new DBAccess();

        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetInventoryCount()
        {
            int inventoryCount = db.GetInventoryCount();
            return Json(new { count = inventoryCount }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInventoryCountByProject(int projectId)
        {
            int inventoryCount = db.GetInventoryCountByProject(projectId);
            return Json(new { count = inventoryCount }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCustomerCount()
        {
            int customerCount = db.GetTotalCustomerCount();
            return Json(new { count = customerCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetRegistrationCount()
        {
            int registrationCount = db.GetRegistrationCount();
            return Json(new { count = registrationCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetRegistrationCountByProject(int projectId)
        {
            int registrationCount = db.GetRegistrationCountByProject(projectId);
            return Json(new { count = registrationCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetTransferedRegistrationCount()
        {
            int transferedCount = db.GetTransferedRegistrationCount();
            return Json(new { count = transferedCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetRefundRegistrationCount()
        {
            int refundCount = db.GetRefundRegistrationCount();
            return Json(new { count = refundCount }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUsersCount()
        {
            int userCount = db.GetUsersCount();
            return Json(new { count = userCount }, JsonRequestBehavior.AllowGet);
        }


        //get total paid payments
        public JsonResult GetTotalPaidPayment()
        {
            int paymentCount = db.TotalPaidAmount();
            return Json(new { count = paymentCount }, JsonRequestBehavior.AllowGet);
        }


        //get total paid payments by prpject
        public JsonResult GetTotalPaidPaymentByProject(int projectId)
        {
            int paymentCount = db.TotalPaidAmountByProject(projectId);
            return Json(new { count = paymentCount }, JsonRequestBehavior.AllowGet);
        }
        
        //get total due payments by prpject
        public JsonResult GetTotalDuePayment()
        {
            int paymentCount = db.TotalDueAmount();
            return Json(new { count = paymentCount }, JsonRequestBehavior.AllowGet);
        }
          
        //get total due payments by prpject
        public JsonResult GetTotalDuePaymentByProject(int projectId)
        {
            int paymentCount = db.TotalDueAmountByProject(projectId);
            return Json(new { count = paymentCount }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDetailedPaidAmounts(int? projectId)
        {
            if (projectId == null)
            {
                Tuple<int, int, int> detailedAmounts = db.DetailedTotalPaidAmount();

                return Json(new
                {
                    paidAmount = detailedAmounts?.Item1 ?? 0,
                    refundFee = detailedAmounts?.Item2 ?? 0,
                    transferFee = detailedAmounts?.Item3 ?? 0
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                Tuple<int, int, int> detailedAmounts = db.DetailedTotalPaidAmountByProject(projectId);

                return Json(new
                {
                    paidAmount = detailedAmounts?.Item1 ?? 0,
                    refundFee = detailedAmounts?.Item2 ?? 0,
                    transferFee = detailedAmounts?.Item3 ?? 0
                }, JsonRequestBehavior.AllowGet);
            }
        } 

    }
}
