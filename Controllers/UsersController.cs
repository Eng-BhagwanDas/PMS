using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace Property_Management_System.Controllers
{
    public class UsersController : Controller
    {
        DBAccess db = new DBAccess();






        public ActionResult ListAllUsers()
        {
            if (Session["username"] != null)
            {
                var userList = db.GetAllUsers();

                return View(userList);
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }




        public ActionResult GetRoles()
        {

            var roles_list = db.GetRolesList();


            return Json(roles_list, JsonRequestBehavior.AllowGet);
        }



        // GET: User/Create
        public ActionResult Create()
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
        public JsonResult AddUser(Users user)
        {
            try
            {
                // Call the GetUserId stored procedure to get the new User_Id
               

                string username = Session["username"] as string;
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files[0];

                string fname = $"{user.User_Fname}{user.User_Lname}_{"Profiepicture"}.jpg";

                string folderPath = Path.Combine(Server.MapPath("~/Userpictures/"));
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Upload user data to the database with the obtained new User_Id
                int result = db.UploadUserDataToDb(user.User_Fname, user.User_Lname, user.User_Phone, user.User_Gender,
                 user.User_Address, user.User_Email, user.Role_Id, fname, username);

                if (result > 0)
                {
                    // Get the complete folder path and store the file inside it.
                    string fpath = Path.Combine(folderPath, fname);
                    file.SaveAs(fpath);
                    return Json(new { success = true, message = "User added successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Error adding user: " });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error adding user: " + ex.Message });
            }
        }

        public ActionResult EditUser(int id)
        {
            // Retrieve the user from the database based on the provided ID
            Users user = db.GetUserById(id);

            if (user == null)
            {
                // Handle the case where the user with the given ID is not found
                return HttpNotFound();
            }

            // Pass the user data to the view for editing
            return View(user);
        }

        [HttpPost]
        public JsonResult EditUser(Users user)
        {
            try
            {
                string username = Session["username"] as string;
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files[0];

                // Check if a new picture is uploaded
                if (file != null && file.ContentLength > 0)
                {
                    // Generate a new file name based on user information
                    string fname = $"{user.User_Fname}{user.User_Lname}_{"Profiepicture"}.jpg";

                    string folderPath = Path.Combine(Server.MapPath("~/Userpictures/"));

                    // Save the file to the server
                    string fpath = Path.Combine(folderPath, fname);
                    file.SaveAs(fpath);

                    // Update the user information with the new picture
                    db.UpdateUserDataWithPicture(user.User_Id, user.User_Fname, user.User_Lname, user.User_Phone, user.User_Gender,
                        user.User_Address, user.User_Email, user.Role_Id, fname, username);
                }
                else
                {
                    
                }

                return Json(new { success = true, message = "User updated successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error updating user: " + ex.Message });
            }
        }

        [HttpPost]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                // Save changes to the database
                int result = db.DeactivateUserStatus(id);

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