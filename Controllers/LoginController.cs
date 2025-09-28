using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Property_Management_System.Models.Login;
using Property_Management_System.Models.DatabaseAccessLayer;

namespace Property_Management_System.Controllers
{
    public class LoginController : Controller
    {

        DBAccess db = new DBAccess();

        // GET: Login
        public ActionResult Index()
        {
            return View();
        }



        [HttpPost]
        public ActionResult Authenticate(Login loginModel)
        {
            if (ModelState.IsValid)
            {
                string User = loginModel.Username;
                string Pass = loginModel.Password;

                if (User == null || User == "" || Pass == null || Pass == "")
                {
                    ViewBag.ErrorMessage = "Username or Password is incorrect";
                    return View("Index");
                }
                else
                {
                    if (db.IsValidUser(User, Pass))
                    {
                        int userid = db.getuserIdByUserName(User);
                        DataTable dtemp = new DataTable();
                        dtemp = db.GetUserDetails(userid);

                        Session["FirstName"] = dtemp.Rows[0]["User_Fname"].ToString();
                        Session["LastName"] = dtemp.Rows[0]["User_Lname"].ToString();
                        Session["Email"] = dtemp.Rows[0]["User_Email"].ToString();
                        Session["Username"] = User;
                        Session["UserID"] = userid;
                        Session["Role_Id"] = dtemp.Rows[0]["Role_Id"].ToString();
                        Session["Picture"] = dtemp.Rows[0]["Picture"].ToString();

                        return Json(new { success = true });
                    }
                    else
                    {
                        if (db.IsAccountLocked(User))
                        {
                            ViewBag.ErrorMessage = "Your account is locked. Please Contact Support!";
                        }
                        else
                        {
                            User = "";
                            ViewBag.ErrorMessage = "Invalid username or password.";
                        }
                    }
                }
            }

            return Json(new { success = false, message = ViewBag.ErrorMessage });
        }



    }
}