using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;

namespace Property_Management_System.Controllers
{
    public class RegistrationController : Controller
    {
        private RegistrationDb registrationDb = new RegistrationDb();
        private BookingDb bookingDb = new BookingDb();
        private CustomerDb customerDb = new CustomerDb();
        private CategoriesDb catdb = new CategoriesDb();
        private TypesDb typesdb = new TypesDb();

        DBAccess db = new DBAccess();
        string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;




        //Update File Controller Action
        [HttpPost]
        public ActionResult UpdateFile(int fileId)
        {
            try
            {
                var file = Request.Files["file"];
                var fileTypes = db.GetRegistrationFilesTypesFromDatabase();
                if (file != null && file.ContentLength > 0)
                {
                    // Fetch existing file details from the database
                    var existingFile = db.GetRegistrationFileDetailsById(fileId);

                    if (existingFile != null)
                    {
                        var selectedFileType = fileTypes.FirstOrDefault(ft => ft.RegistrationUploadFile_Id == existingFile.FileType);

                        // Save the new file to the Uploads folder
                        string folderPath = Path.Combine(Server.MapPath("~/RegistrationUploads/"), existingFile.RegNumber.ToString());
                        string newFileName = $"{existingFile.FileName}";
                        string filePath = Path.Combine(folderPath, newFileName);

                        // Save the new file
                        file.SaveAs(filePath);

                        // Update the database with the new file details
                        db.UpdateRegistrationFileDetails(fileId, newFileName, existingFile.FileType);

                        // Separate filename from full path
                        string justFileName = Path.GetFileName(filePath);

                        return Json(new { success = true, fileName = justFileName });
                    }
                    else
                    {
                        return Json(new { success = false, message = "File not found." });
                    }
                }

                return Json(new { success = false, message = "File not provided or empty." });
            }
            catch (Exception ex)
            {
                // Handle the exception
                return Json(new { success = false, message = ex.Message });
            }
        }




        //DownLoad File Controller Action




        public ActionResult Download(int fileId)
        {
            // Fetch the file details from GetAttachmentsByCustomerId based on fileId
            var attachment = db.GetRegistrationAttachmentById(fileId);

            if (attachment != null)
            {
                // Construct the full path to the file
                var filePath = Path.Combine(Server.MapPath("~/RegistrationUploads/"), attachment.RegNumber.ToString(), attachment.FileName);

                // Provide the file for download
                return File(filePath, "application/octet-stream", attachment.FileName);
            }

            // Handle the case where the file details are not found
            return HttpNotFound();
        }


        //Attachments View Action
        public ActionResult Attachments(string Id)
        {
            if (Session["username"] != null)
            {

                // Fetch attachments for the specified Cust_ID from the database
                List<Registration> attachments = db.GetAttachmentsByRegistrationId(Id);
                ViewBag.RegNumber = Id;

                return View(attachments);
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }







        /*****************************************************************************/












        //Get Files Types for Registration

        public ActionResult GetFileTypes()
        {

            var regfilestypeslist = db.GetRegistrationFilesTypesFromDatabase();


            return Json(regfilestypeslist, JsonRequestBehavior.AllowGet);
        }




        //HTTP GET Upload Files Controller
        [HttpGet]
        public ActionResult UploadFiles(string id)
        {
            if (Session["username"] != null)
            {

                ViewBag.RegNumber = id;
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        //upload

        [HttpPost]
        public ActionResult Upload_Files()
        {
            string regNumber = Request.Form["RegNumber"];
            string username = Session["username"] as string;


            // Fetch file types from GetFileTypes action
            var fileTypes = db.GetRegistrationFilesTypesFromDatabase();


            HttpFileCollectionBase files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];

                string srandomid = Request.Files.AllKeys[i];


                // Retrieve file type for the current file using the correct key

                int fileType = ToParseInt(Request[srandomid]);
                string fname;


                // Checking for Internet Explorer      
                if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {

                    // Find the file type dynamically based on the value obtained from GetFileTypes
                    var selectedFileType = fileTypes.FirstOrDefault(ft => ft.RegistrationUploadFile_Id == fileType);

                    // Use selected file type to construct the filename
                    if (selectedFileType != null)
                    {
                        fname = $"{regNumber}_{selectedFileType.RegistrationUploadFile_Name}_{fileType}{i+1}.jpg";
                    }
                    else
                    {

                        fname = $"{regNumber}_UnknownFileType.jpg";
                    }


                }
                // Get the complete folder path and store the file inside it.      
                string folderPath = Path.Combine(Server.MapPath("~/RegistrationUploads/"), regNumber.ToString());
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Get the complete folder path and store the file inside it.      
                string fpath = Path.Combine(folderPath, fname);
                file.SaveAs(fpath);


                db.UploadRegistrationDataToDb(fname, fpath, fileType, regNumber, username);

            }
            return Json("Hi, " + username + ". Your files uploaded successfully", JsonRequestBehavior.AllowGet);
        }







        //Upload New File
        [HttpPost]
        public ActionResult Upload_NewFiles()
        {
            string regnumber = Request.Form["RegNumber"];
            int filetype = Convert.ToInt32(Request.Form["fileType"]);
            string username = Session["username"] as string;

            // Fetch file types from GetFileTypes action
            var fileTypes = db.GetRegistrationFilesTypesFromDatabase();

            HttpFileCollectionBase files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];

                string fname;


                // Checking for Internet Explorer      
                if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {

                    // Find the file type dynamically based on the value obtained from GetFileTypes
                    var selectedFileType = fileTypes.FirstOrDefault(ft => ft.RegistrationUploadFile_Id == filetype);

                    // Use selected file type to construct the filename
                    if (selectedFileType != null)
                    {
                        Random random = new Random();
                        int randomSuffix = random.Next(100, 1000);
                        //string randomString = GenerateRandomString(3);
                        fname = $"{regnumber}_{selectedFileType.RegistrationUploadFile_Name}_{filetype}{randomSuffix}.jpg";

                    }
                    else
                    {

                        fname = $"{regnumber}_UnknownFileType.jpg";
                    }


                }


                // string folderPath = Path.Combine(Server.MapPath("~/Uploads/"), existingFile.Cust_ID.ToString());
                // Get the complete folder path and store the file inside it.      
                string folderPath = Path.Combine(Server.MapPath("~/RegistrationUploads/"), regnumber.ToString());
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Get the complete folder path and store the file inside it.      
                string fpath = Path.Combine(folderPath, fname);
                file.SaveAs(fpath);


                db.UploadRegistrationDataToDb(fname, fpath, filetype, regnumber, username);

            }
            return Json("Hi, " + username + ". Your files uploaded successfully", JsonRequestBehavior.AllowGet);
        }



        private string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private int ToParseInt(string value)
        {
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            else
            {
                
                return 0; 
            }
        }






        //getting booking info based on the booking id for registration --- after clicking register button in ListAllBookings
        public ActionResult GetRegInfoForBookingId(int bookingid)
        {

            var bookingInfo = bookingDb.GetBookingById(bookingid);


            return Json(bookingInfo, JsonRequestBehavior.AllowGet);
        }




        //get Types list


        [HttpGet]
        public ActionResult GetInventoryList(int categoryId, int typeId, int projectId)
        {


            if (Session["username"] != null)
            {

                var inventoryList = registrationDb.ListAllInventoryForDropdown(categoryId, typeId, projectId);


                return Json(inventoryList, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        //get filtered schedules list


        public ActionResult GetSchedulesList(int categoryId, int typeId)
        {

            var schedules = registrationDb.GetFilteredSchedulesFromDatabase(categoryId, typeId);


            return Json(schedules, JsonRequestBehavior.AllowGet);
        }


        //get Types list


        [HttpGet]
        public ActionResult GetTypesLists()
        {

            var TypesList = registrationDb.GetTypesFromDatabase();


            return Json(TypesList, JsonRequestBehavior.AllowGet);
        }




        //get Categories list


        [HttpGet]
        public ActionResult GetCategoriesLists()
        {

            var categoriesList = registrationDb.GetCategoriesFromDatabase();


            return Json(categoriesList, JsonRequestBehavior.AllowGet);
        }





        //get customers list


        [HttpGet]
        public ActionResult GetCustomersLists()
        {

            var customersList = customerDb.ListAllCustomersForDropdown();


            return Json(customersList, JsonRequestBehavior.AllowGet);
        }


        //getting list of paymentschedules to create schedule for every user

        [HttpPost]
        public ActionResult GetPaymentDetailsBySchedule(string createschedule_id)
        {
            var paymentDetails = db.GetPaymentDetailsBySchedule(createschedule_id);
            return Json(paymentDetails, JsonRequestBehavior.AllowGet);
        }

        //get schedule list


        public ActionResult GetTotalAmountToBePaid(string createschedule_id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("GetTotalAmountToBePaid", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@createschedule_id", createschedule_id);

                        var totalAmountToBePaid = (int)cmd.ExecuteScalar();
                        return Json(totalAmountToBePaid, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetTotalAmountToBePaid: {ex.Message}");
                throw;
            }
        }


        public ActionResult GetSchedules()
        {

            var schedules = db.GetSchedulesFromDatabase();


            return Json(schedules, JsonRequestBehavior.AllowGet);
        }

        // GET: Registration
        public ActionResult ListAllRegistrations()
        {

            if (Session["username"] != null)
            {

                List<Registration> registrations = registrationDb.ListAllRegistrations();
                return View(registrations);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }



        public ActionResult GetRegisterationByProject(int projectId)
        {
            // Call a method to get inventory data based on the project ID
            List<Registration> registrationList = registrationDb.GetRegistrationByProjectFromDatabase(projectId);

            // Return the inventory data as JSON
            return Json(registrationList, JsonRequestBehavior.AllowGet);
        }



        // GET: Registration/Create
        public ActionResult AddRegistration(int? bookingId)
        {

            if (Session["username"] != null)
            {
                var registration = new Registration();

                if (bookingId.HasValue)
                {
                    registration.BookingId = bookingId.Value;
                }
                else
                {


                }


                //registration.RegNumber = GenerateRegistrationNumber();

                return View(registration);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        public string GenerateRegistrationNumber()
        {


            // Sample logic (customize as needed):
            string uniqueIdentifier = Guid.NewGuid().ToString("N").Substring(0, 6);
            string registrationNumber = DateTime.Now.ToString("yyyyMMdd") + uniqueIdentifier;

            return registrationNumber;
        }


        [HttpPost]
        public JsonResult AddRegistration(RegistrationPaymentCommon registrationPaymentCommon)
        {
            string regNumber = GenerateRegistrationNumber();
            int result = registrationDb.AddRegistration(registrationPaymentCommon, regNumber);

            if (result != 0)
            {
                ViewBag.RegNumber = regNumber;

                return Json(new
                {
                    success = true,
                    message = "Registration added successfully",
                    reg = regNumber
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Failed to add Registration." }, JsonRequestBehavior.AllowGet);
            }
        }




        //Get: edit registration

        [HttpGet]
        public ActionResult EditRegistration(string RegNumber)
        {

            if (Session["username"] != null)
            {
                var registration = registrationDb.GetRegistrationById(RegNumber);

                if (registration == null)
                {
                    return HttpNotFound();
                }

                ViewBag.Customers = new SelectList(customerDb.ListAllCustomersForDropdown(), "Value", "Text");
                ViewBag.Categories = new SelectList(catdb.ListAllCategories(), "CategoryId", "CategoryName");
                ViewBag.Types = new SelectList(typesdb.GetTypesFromDatabase(), "TypeId", "TypeName");


                //ViewBag.Inventories = new SelectList(registrationDb.ListAllInventoryForDropdown(registration.CategoryId, registration.TypeId), "Value", "Text");
                //ViewBag.AllInventories = registrationDb.GetInventories();
                return View(registration);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditRegistration(Registration registration)
        {
            if (ModelState.IsValid)
            {
                
                    int result = registrationDb.UpdateRegistration(registration);

                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Registration Updated Succesfully";
                        return RedirectToAction("ListAllRegistrations");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Error Updating Registration";
                    }
                


            }


            ViewBag.Customers = new SelectList(customerDb.ListAllCustomersForDropdown(), "Value", "Text");
            ViewBag.Categories = new SelectList(catdb.ListAllCategories(), "CategoryId", "CategoryName");
            ViewBag.Types = new SelectList(typesdb.GetTypesFromDatabase(), "TypeId", "TypeName");

            //ViewBag.Inventories = new SelectList(registrationDb.ListAllInventoryForDropdown(registration.CategoryId, registration.TypeId), "Value", "Text");
            //ViewBag.AllInventories = registrationDb.GetInventories();
            return View(registration);
        }

    }
}
