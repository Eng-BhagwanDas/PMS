using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Antlr.Runtime.Tree;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;

namespace Property_Management_System.Controllers
{
    public class CustomerController : Controller
    {
        private CustomerDb customerDb = new CustomerDb();

        DBAccess db = new DBAccess();




        /*****************************************************************************/

        //Update File Controller Action
        [HttpPost]
        public ActionResult UpdateFile(int fileId)
        {
            try
            {
                var file = Request.Files["file"];
                var fileTypes = db.GetCustomerFilesTypesFromDatabase();
                if (file != null && file.ContentLength > 0)
                {
                    // Fetch existing file details from the database
                    var existingFile = db.GetFileDetailsById(fileId);

                    if (existingFile != null)
                    {

                        var selectedFileType = fileTypes.FirstOrDefault(ft => ft.Cust_UploadFileId == existingFile.FileType);
                        // Save the new file to the Uploads folder
                        string folderPath = Path.Combine(Server.MapPath("~/Uploads/"), existingFile.Cust_ID.ToString());
                        string newFileName = $"{existingFile.Cust_ID}_{selectedFileType.Cust_UploadFileName}.jpg";
                        string filePath = Path.Combine(folderPath, newFileName);

                        // Save the new file
                        file.SaveAs(filePath);

                        // Update the database with the new file details
                        db.UpdateFileDetails(fileId, newFileName, existingFile.FileType);

                        return Json(new { success = true });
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
            var attachment = db.GetAttachmentById(fileId);

            if (attachment != null)
            {
                // Construct the full path to the file
                var filePath = Path.Combine(Server.MapPath("~/Uploads/"), attachment.Cust_ID.ToString(), attachment.FileName);

                // Provide the file for download
                return File(filePath, "application/octet-stream", attachment.FileName);
            }

            // Handle the case where the file details are not found
            return HttpNotFound();
        }


        //Attachments View Action
        public ActionResult Attachments(int custId)
        {

            if (Session["username"] != null)
            {
                // Fetch attachments for the specified Cust_ID from the database
                List<Customer> attachments = db.GetAttachmentsByCustomerId(custId);

                ViewBag.custId = custId;

                return View(attachments);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }







        /*****************************************************************************/


        public ActionResult GetFileTypes()
        {

            var custfilestypeslist = db.GetCustomerFilesTypesFromDatabase();


            return Json(custfilestypeslist, JsonRequestBehavior.AllowGet);
        }










        [HttpGet]
        public ActionResult UploadFiles(int Id)
        {

            if (Session["username"] != null)
            {

                ViewBag.CustId = Id;
                return View();
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        public ActionResult Upload_Files()
        {
            int custId = Convert.ToInt32(Request.Form["CustId"]);

            string username = Session["username"] as string;


            // Fetch file types from GetFileTypes action
            var fileTypes = db.GetCustomerFilesTypesFromDatabase();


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
                    var selectedFileType = fileTypes.FirstOrDefault(ft => ft.Cust_UploadFileId == fileType);

                    // Use selected file type to construct the filename
                    if (selectedFileType != null)
                    {
                        fname = $"{custId}_{selectedFileType.Cust_UploadFileName}.jpg";
                    }
                    else
                    {

                        fname = $"{custId}_UnknownFileType.jpg";
                    }


                }


                // string folderPath = Path.Combine(Server.MapPath("~/Uploads/"), existingFile.Cust_ID.ToString());
                // Get the complete folder path and store the file inside it.      
                string folderPath = Path.Combine(Server.MapPath("~/Uploads/"), custId.ToString());
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Get the complete folder path and store the file inside it.      
                string fpath = Path.Combine(folderPath, fname);
                file.SaveAs(fpath);


                db.UploadCustomersDataToDb(fname, fpath, fileType, custId, username);

            }
            return Json("Hi, " + username + ". Your files uploaded successfully", JsonRequestBehavior.AllowGet);
        }


        //Upload New File
        [HttpPost]
        public ActionResult Upload_NewFiles()
        {
            int custId = Convert.ToInt32(Request.Form["CustId"]);
            int filetype = Convert.ToInt32(Request.Form["fileType"]);
            string username = Session["username"] as string;

            // Fetch file types from GetFileTypes action
            var fileTypes = db.GetCustomerFilesTypesFromDatabase();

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
                    var selectedFileType = fileTypes.FirstOrDefault(ft => ft.Cust_UploadFileId == filetype);

                    // Use selected file type to construct the filename
                    if (selectedFileType != null)
                    {
                        fname = $"{custId}_{selectedFileType.Cust_UploadFileName}.jpg";
                    }
                    else
                    {

                        fname = $"{custId}_UnknownFileType.jpg";
                    }


                }


                // string folderPath = Path.Combine(Server.MapPath("~/Uploads/"), existingFile.Cust_ID.ToString());
                // Get the complete folder path and store the file inside it.      
                string folderPath = Path.Combine(Server.MapPath("~/Uploads/"), custId.ToString());
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Get the complete folder path and store the file inside it.      
                string fpath = Path.Combine(folderPath, fname);
                file.SaveAs(fpath);


                db.UploadCustomersDataToDb(fname, fpath, filetype, custId, username);

            }
            return Json("Hi, " + username + ". Your files uploaded successfully", JsonRequestBehavior.AllowGet);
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





        public ActionResult ListCustomers()
        {

            if (Session["username"] != null)
            {

                List<Customer> customers = customerDb.ListAllCustomers();
                return View(customers);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }



        //get customer details for transfer

        [HttpPost]
        public ActionResult GetTransferDetails(int custId)
        {
            // Call the database method to get customer details
            var customerDetails = db.GetCustomerDetailsById(custId);

            // Return customer details as JSON
            if (customerDetails != null)
            {
                return Json(new
                {
                    Cust_FName = customerDetails.Cust_Fname,
                    Cust_LName = customerDetails.Cust_Lname,
                    Cust_CNIC = customerDetails.Cust_CNIC,
                    Cust_Email = customerDetails.Cust_Email,
                    Cust_Phone = customerDetails.Cust_Phone
                });
            }

            // Handle case when customer is not found
            return Json(new { success = false, message = "Customer not found" });
        }





        // GET: Customer
        public ActionResult CreateCustomer()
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
        public ActionResult CreateCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int addedCustId = customerDb.AddCustomer(customer);

                    if (addedCustId > 0)
                    {
                        TempData["SuccessMessage"] = "Customer added successfully!";
                        ModelState.Clear();
                        // Redirect to the UploadFiles action with the added Cust_ID
                        return RedirectToAction("UploadFiles", new { id = addedCustId });
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Error Creating new Customer";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = "Error: " + ex.Message;
                }
            }

            return View(customer);
        }


        [HttpGet]
        public ActionResult EditCustomer(int id)
        {

            if (Session["username"] != null)
            {

                var customer = customerDb.GetcustomerById(id);

                if (customer == null)
                {
                    return HttpNotFound();
                }

                return View(customer);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int result= customerDb.UpdateCustomer(customer);

                    if(result > 0)
                    {
                        TempData["SuccessMessage"] = "Customer Updated Succesfully";
                        return RedirectToAction("ListCustomers");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Error Updating Customer";
                    }
                }
                catch (Exception ex)
                {
                 
                    ModelState.AddModelError("", "An error occurred while updating the customer.");
                }
            }

           
            return View(customer);
        }

    }
}
