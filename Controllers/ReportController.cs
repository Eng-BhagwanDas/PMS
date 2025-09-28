using Property_Management_System.Models.DatabaseAccessLayer;
using Property_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Property_Management_System.Controllers
{
    public class ReportController : Controller
    {
        // GET: Report
        public ActionResult GetAllSurcharge()
        {
           

            return View();
        }
    }
}