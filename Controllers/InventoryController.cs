using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;

namespace Property_Management_System.Controllers
{
    public class InventoryController : Controller
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;
        DBAccess db = new DBAccess();





        //#################################################################################################################################//
        //#####################################################  INVENTRORY CONTROLLER ####################################################//
        //#################################################################################################################################//

        public ActionResult DownloadSample()
        {
            // Path to the sample file
            string filePath = Server.MapPath("~/InventoryFile/SampleInventory");

            // Check if the file exists
            if (System.IO.File.Exists(filePath))
            {
                // Provide the file for download
                return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SampleInventory.xlsx");
            }
            else
            {
                // If the file doesn't exist, return an error message or redirect
                return Content("Sample file not found.");
            }
        }
        public ActionResult GetInventoryByProject(int projectId)
        {
            // Call a method to get inventory data based on the project ID
            List<Inventory> inventoryList = db.GetInventoryByProjectFromDatabase(projectId);

            // Return the inventory data as JSON
            return Json(inventoryList, JsonRequestBehavior.AllowGet);
        }


        //get the filerecords by project id
        public ActionResult GetFilerecordsByProject(int projectId)
        {
            // Call a method to get inventory data based on the project ID
            List<FileRecords> filerecords = db.GetFilerecordsByProjectFromDatabase(projectId);

            // Return the files record data as JSON
            return Json(filerecords, JsonRequestBehavior.AllowGet);
        }





        //Get List of all projects
        public ActionResult GetProjectsList()
        {

            var projects = db.GetProjectsFromDatabase();


            return Json(projects, JsonRequestBehavior.AllowGet);
        }

        //list all files
        public ActionResult FileRecords()
        {

            if (Session["username"] != null)
            {
                List<FileRecords> filerecords = GetFileRecordsFromDatabase();
                return View(filerecords);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }


        public ActionResult DeleteConfirmation(int id)
        {

            if (Session["username"] != null)
            {
                //TempData["Deleteconfirmation"] = "Are you sure to delete file";
                ViewBag.FileId = id;

                return View();
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }


        [HttpPost]
        public ActionResult DeleteFile(int id)
        {
            var result = DeleteFileRecordAndInventoryRecord(id);

            if (result.FileInUse)
            {
                return Json(new { success = false, message = "File in Use!" });
            }

            if (result.DeletionSuccess)
            {
                TempData["SuccessMessage"] = "File has been deleted successfully.";
                return Json(new { success = true });
            }
            else
            {
                ModelState.AddModelError("", "Failed to delete File.");
                return Json(new { success = false, message = "Failed to delete File." });
            }
        }



        // GET: Inventory/Edit/{id}
        public ActionResult Edit(int id)
        {

            if (Session["username"] != null)
            {
                List<Project> projects = GetProjectsFromDatabase();
                List<Categories> categories = GetCategoriesFromDatabase();
                List<Types> types = GetTypesFromDatabase();

                // Set ViewBag properties
                ViewBag.Projects = new SelectList(projects, "Project_Id", "Project_Name");
                ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
                ViewBag.Types = new SelectList(types, "TypeId", "TypeName");


                var inventory = GetInventoryById(id);

                if (inventory == null)
                {
                    return HttpNotFound();
                }

                return View(inventory);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        //POST : INVENTORY EDIT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                int result = UpdateInventoryById(inventory);


                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Inventory Updated Succesfully";
                    return RedirectToAction("ListInventory");
                }
                else
                {
                    TempData["ErrorMessage"] = "Error Updating Inventory";
                }
            }

            List<Project> projects = GetProjectsFromDatabase();
            List<Categories> categories = GetCategoriesFromDatabase();
            List<Types> types = GetTypesFromDatabase();

            // Set ViewBag properties
            ViewBag.Projects = new SelectList(projects, "Project_Id", "Project_Name");
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
            ViewBag.Types = new SelectList(types, "TypeId", "TypeName");

            return View(inventory);
        }


        //delete single inventory
        [HttpPost]
        public ActionResult DeleteInventory(int id)
        {
            int result = DeleteSingleInventoryRecord(id);

            if (result > 0)
            {
                TempData["SuccessMessage"] = "Record has been deleted successfully.";
                return Json(new { success = true });
            }
            else
            {
                ModelState.AddModelError("", "Failed to delete Record.");
                return Json(new { success = false });
            }
        }

       



        public ActionResult ListInventory()
        {

            if (Session["username"] != null)
            {
                var inventoryList = GetInventoryFromDatabase();
                return View(inventoryList);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }


        }

        public ActionResult Index()
        {

            if (Session["username"] != null)
            {

                // Retrieve projects, categories, and types from the database
                List<Project> projects = GetProjectsFromDatabase();
                List<Categories> categories = GetCategoriesFromDatabase();
                List<Types> types = GetTypesFromDatabase();

                // Set ViewBag properties
                ViewBag.Projects = new SelectList(projects, "Project_Id", "Project_Name");
                ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
                ViewBag.Types = new SelectList(types, "TypeId", "TypeName");

                // Get inventory list from the database
                // var inventoryList = GetInventoryFromDatabase();

                // Pass the inventory list to the view
                return View();
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }
        [HttpPost]
        public ActionResult Upload(HttpPostedFileBase file, int projectDropdown, int categoryDropdown, int typeDropdown, Inventory inventory)
        {
            if (file != null && file.ContentLength > 0)
            {
                using (var package = new ExcelPackage(file.InputStream))
                {
                    var worksheet = package.Workbook.Worksheets[1];

                    var inventoryList = new List<Inventory>();

                    var selectedPlotCategories = Request.Form.GetValues("plotCategory")?.ToList();



                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        inventoryList.Add(new Inventory
                        {
                            Project_Id = projectDropdown,
                            CategoryId = categoryDropdown,
                            TypeId = typeDropdown,
                            Phase = worksheet.Cells[row, 1].Text,
                            Sector = worksheet.Cells[row, 2].Text,
                            Block = worksheet.Cells[row, 3].Text,
                            Number = worksheet.Cells[row, 4].Text,
                            Amount = decimal.Parse(worksheet.Cells[row, 5].Text),
                            Size_SqFt = decimal.Parse(worksheet.Cells[row, 6].Text),
                            Description = worksheet.Cells[row, 7].Text,
                            Booking_Amount = decimal.Parse(worksheet.Cells[row, 8].Text),
                            Downpayment = decimal.Parse(worksheet.Cells[row, 9].Text),
                            Status = 0,
                            PlotCategory = selectedPlotCategories

                        });
                    }

                    // here getting filename 
                    var fileName = Path.GetFileName(file.FileName);

                    // saving to db in both tables invnetory and its record
                    SaveInventoryToDatabase(inventoryList, fileName, inventory);
                    TempData["SuccessMessage"] = "File Data Uploaded Successfully!";

                    return RedirectToAction("ListInventory");
                }
            }
            
            return RedirectToAction("Index");
        }



        //#################################################################################################################################//
        //#####################################################  DB METHODS ###############################################################//
        //#################################################################################################################################//
        

        private void SaveInventoryToDatabase(List<Inventory> inventoryList, string fileName, Inventory inventry)
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();

                // Check if the filename already exists in tbl_InventoryFileRecord
                using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM tbl_InventoryFileRecord WHERE FileName = @FileName", con))
                {
                    checkCmd.Parameters.AddWithValue("@FileName", fileName);
                    int fileCount = (int)checkCmd.ExecuteScalar();

                    if (fileCount > 0)
                    {
                        // Filename already exists, displaying an error message
                        TempData["ErrorMessage"] = "Filename already exists!";
                        return;
                    }
                }

                // If filename doesn't exist, proceed with saving data
                using (var cmd = new SqlCommand("ImportInventory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var dataTable = new DataTable();
                    dataTable.Columns.Add("Project_Id", typeof(int));
                    dataTable.Columns.Add("CategoryId", typeof(int));
                    dataTable.Columns.Add("TypeId", typeof(int));
                    dataTable.Columns.Add("Phase", typeof(string));
                    dataTable.Columns.Add("Sector", typeof(string));
                    dataTable.Columns.Add("Block", typeof(string));
                    dataTable.Columns.Add("Number", typeof(string));
                    dataTable.Columns.Add("Amount", typeof(decimal));
                    dataTable.Columns.Add("Size_SqFt", typeof(decimal));
                    dataTable.Columns.Add("Description", typeof(string));
                    dataTable.Columns.Add("Booking_Amount", typeof(decimal));
                    dataTable.Columns.Add("Downpayment", typeof(decimal));
                    dataTable.Columns.Add("Status", typeof(bool));
                    dataTable.Columns.Add("PlotCategory", typeof(string));

                    foreach (var inventory in inventoryList)
                    {
                        var plotCategories = string.Join(",", inventory.PlotCategory ?? Enumerable.Empty<string>());

                        dataTable.Rows.Add(
                            inventory.Project_Id, inventory.CategoryId, inventory.TypeId,
                            inventory.Phase, inventory.Sector, inventory.Block, inventory.Number,
                            inventory.Amount, inventory.Size_SqFt, inventory.Description,
                            inventory.Booking_Amount, inventory.Downpayment, inventory.Status,plotCategories
                        );
                    }

                    var parameter = cmd.Parameters.AddWithValue("@Inventory", dataTable);
                    parameter.SqlDbType = SqlDbType.Structured;
                    parameter.TypeName = "InventoryType";

                    cmd.Parameters.AddWithValue("@UploadedDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@CreatedBy", inventry.CreatedBy);
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@Project_Id", inventoryList[0].Project_Id);

                    cmd.ExecuteNonQuery();
                }

                }
            }

        //deleting all records against file and also the file
        public FileRecords DeleteFileRecordAndInventoryRecord(int srno)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM tbl_Inventory WHERE Status = '1' AND SrNo = @SrNo", con))
                {
                    checkCmd.Parameters.AddWithValue("@SrNo", srno);
                    int fileCount = (int)checkCmd.ExecuteScalar();

                    if (fileCount > 0)
                    {
                        // Status is 1 means file in use
                        return new FileRecords { FileInUse = true, DeletionSuccess = false };
                    }
                }

                using (var cmd = new SqlCommand("DeleteInventoryAndFileRecord", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SrNo", srno);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return new FileRecords { FileInUse = false, DeletionSuccess = rowsAffected > 0 };
                }
            }
        }



        //deleting single record of inventory
        public int DeleteSingleInventoryRecord(int inventoryId)
        {
            int i = 0;
            using (SqlConnection con = new SqlConnection(cs))
            {
                try 
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DeleteSingleInventoryRecord", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inventory_id", inventoryId);
                    return cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
                finally
                {
                     con.Close();
                }

            }
            return i;
        }


        //getting filerecords from tbl_InventoryFileRecord

        public List<FileRecords> GetFileRecordsFromDatabase()
        {
            List<FileRecords> fileRecordsList = new List<FileRecords>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("GetFileRecords", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            fileRecordsList.Add(new FileRecords
                            {
                                SrNo = Convert.ToInt32(dr["SrNo"]),
                                FileName = dr["FileName"].ToString()
                            });
                        }
                    }
                }
            }
            return fileRecordsList;
        }



        //getting list of all inventory
        public List<Inventory> GetInventoryFromDatabase()
        {
            List<Inventory> inventoryList = new List<Inventory>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DisplayInventory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            inventoryList.Add(new Inventory
                            {
                                Inventory_ID = Convert.ToInt32(dr["Inventory_ID"]),
                                Project = dr["Project_Name"].ToString(),
                                Category = dr["CategoryName"].ToString(),
                                Type = dr["TypeName"].ToString(),
                                Phase = dr["Phase"].ToString(),
                                Sector = dr["Sector"].ToString(),
                                Block = dr["Block"].ToString(),
                                Number = dr["Number"].ToString(),
                                Amount = Convert.ToDecimal(dr["Amount"]),
                                Size_SqFt = Convert.ToDecimal(dr["Size_SqFt"]),
                                Description = dr["Description"].ToString(),
                                Booking_Amount = Convert.ToDecimal(dr["Booking_Amount"]),
                                Downpayment = Convert.ToDecimal(dr["Downpayment"]),
                                Status = Convert.ToInt32(dr["Status"])
                            });
                        }
                    }
                }
            }
            return inventoryList;
        }




        //GetInventoryById
        public Inventory GetInventoryById(int inventoryid)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_Inventory WHERE inventory_id = @inventory_id", con);
                cmd.Parameters.AddWithValue("@inventory_id", inventoryid);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new Inventory
                    {
                        Inventory_ID = Convert.ToInt32(dr["inventory_id"]),
                        Project_Id = Convert.ToInt32(dr["Project_Id"]),
                        CategoryId = Convert.ToInt32(dr["CategoryiD"]),
                        TypeId = Convert.ToInt32(dr["TypeiD"]),
                        Phase = dr["Phase"].ToString(),
                        Sector = dr["Sector"].ToString(),
                        Block = dr["Block"].ToString(),
                        Number = dr["Number"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"]),
                        Size_SqFt = Convert.ToDecimal(dr["Size_SqFt"]),
                        Description = dr["Description"].ToString(),
                        Booking_Amount = Convert.ToDecimal(dr["Booking_Amount"]),
                        Downpayment = Convert.ToDecimal(dr["Downpayment"])
                    };
                }
                else
                {
                    return null;
                }
            }
        }


        //update inventory 

        public int UpdateInventoryById(Inventory registration)
        {
            int i;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand command = new SqlCommand("UpdateInventory", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@inventory_id", registration.Inventory_ID);
                    command.Parameters.AddWithValue("@project_id", registration.Project_Id);
                    command.Parameters.AddWithValue("@CategoryId", registration.CategoryId);
                    command.Parameters.AddWithValue("@TypeId", registration.TypeId);
                    command.Parameters.AddWithValue("@Phase", registration.Phase);
                    command.Parameters.AddWithValue("@Sector", registration.Sector);
                    command.Parameters.AddWithValue("@Block", registration.Block);
                    command.Parameters.AddWithValue("@Number", registration.Number);
                    command.Parameters.AddWithValue("@amount", registration.Amount);
                    command.Parameters.AddWithValue("@size_sqft", registration.Size_SqFt);
                    command.Parameters.AddWithValue("@description", registration.Description);
                    command.Parameters.AddWithValue("@booking_amount", registration.Booking_Amount);
                    command.Parameters.AddWithValue("@downpayment", registration.Downpayment);
                    command.Parameters.AddWithValue("@ModifiedBy", registration.ModifiedBy);
                    command.Parameters.AddWithValue("@ModifiedON", DateTime.Now);

                    i = command.ExecuteNonQuery();
                }
            }

            return i;
        }

        //  method to get available Project_Id values
        public List<SelectListItem> GetProjects()
        {
            List<SelectListItem> projects = new List<SelectListItem>();

            
            List<Project> projectList = GetProjectsFromDatabase();

            foreach (var project in projectList)
            {
                projects.Add(new SelectListItem
                {
                    Text = project.Project_Name,
                    Value = project.Project_Id.ToString()
                });
            }

            return projects;
        }

        // method to get available CategoryId values
        private List<SelectListItem> GetCategories()
        {
            List<SelectListItem> categories = new List<SelectListItem>();

           
            List<Categories> categoryList = GetCategoriesFromDatabase();

            foreach (var category in categoryList)
            {
                categories.Add(new SelectListItem
                {
                    Text = category.CategoryName, 
                    Value = category.CategoryId.ToString()
                });
            }

            return categories;
        }

        //  method to get available TypeId values
        private List<SelectListItem> GetTypes()
        {
            List<SelectListItem> types = new List<SelectListItem>();

         
            List<Types> typeList = GetTypesFromDatabase();

            foreach (var type in typeList)
            {
                types.Add(new SelectListItem
                {
                    Text = type.TypeName,
                    Value = type.TypeID.ToString()
                });
            }

            return types;
        }



        private List<Types> GetTypesFromDatabase()
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT TypeId, TypeName FROM tbl_types", con))
                {
                    using (var dr = cmd.ExecuteReader())
                    {
                        List<Types> types = new List<Types>();
                        while (dr.Read())
                        {
                            types.Add(new Types
                            {
                                TypeID = Convert.ToInt32(dr["TypeID"]),
                                TypeName = dr["TypeName"].ToString()
                            });
                        }
                        return types;
                    }
                }
            }
        }

            private List<Categories> GetCategoriesFromDatabase()
            {
                using (var con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM tbl_categories", con))
                    {
                        using (var dr = cmd.ExecuteReader())
                        {
                            List<Categories> categories = new List<Categories>();
                            while (dr.Read())
                            {
                                categories.Add(new Categories
                                {
                                    CategoryId = Convert.ToInt32(dr["CategoryID"]),
                                    CategoryName = dr["CategoryName"].ToString()
                                });
                            }
                            return categories;
                        }
                    }
                }
            }

        private List<Project> GetProjectsFromDatabase()
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT Project_Id, Project_Name FROM tbl_projects", con))
                {
                    using (var dr = cmd.ExecuteReader())
                    {
                        List<Project> projects = new List<Project>();
                        while (dr.Read())
                        {
                            projects.Add(new Project
                            {
                                Project_Id = Convert.ToInt32(dr["Project_Id"]),
                                Project_Name = dr["Project_Name"].ToString()
                            });
                        }
                        return projects;
                    }
                }
            }
        }


    }
}
