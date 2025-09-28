using Property_Management_System.Models.DatabaseAccessLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Reporting.WinForms;
using Microsoft.Reporting.WebForms;
using System.IO;


namespace Property_Management_System.Models
{
    public class RegistrationDb
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;
        private BookingDb bookingDb = new BookingDb();


        //get scheules

        // Add this method in your RegistrationController to fetch schedules
        public List<SelectListItem> GetSchedulesFromDatabase()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT createschedule_id, Schedule_name FROM tbl_createschedule", con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<SelectListItem> schedules = new List<SelectListItem>();
                        while (dr.Read())
                        {
                            schedules.Add(new SelectListItem
                            {
                                Value = dr["createschedule_id"].ToString(),
                                Text = dr["Schedule_name"].ToString()
                            });
                        }
                        return schedules;
                    }
                }
            }
        }


        //get types
        public List<Types> GetTypesFromDatabase()
        {
            List<Types> types = new List<Types>();
            SqlConnection con = null;

            try
            {
                con = new SqlConnection(cs);
                con.Open();

                using (var cmd = new SqlCommand("SELECT TypeId, TypeName FROM tbl_types", con))
                {
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            types.Add(new Types
                            {
                                TypeID = Convert.ToInt32(dr["TypeID"]),
                                TypeName = dr["TypeName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return types;
        }

        //get categories
        public List<Categories> GetCategoriesFromDatabase()
        {
            List<Categories> categories = new List<Categories>();
            SqlConnection con = null;

            try
            {
                con = new SqlConnection(cs);
                con.Open();

                using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM tbl_categories", con))
                {
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            categories.Add(new Categories
                            {
                                CategoryId = Convert.ToInt32(dr["CategoryID"]),
                                CategoryName = dr["CategoryName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return categories;
        }

        //filtered Inventory
        public List<Inventory> GetFilteredInventories(int categoryId, int typeId, int projectId)
        {
            List<Inventory> inventories = new List<Inventory>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetFilteredInventories", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@TypeId", typeId);
                    cmd.Parameters.AddWithValue("@Project_Id", projectId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Inventory inventory = new Inventory
                            {
                                Inventory_ID = Convert.ToInt32(reader["Inventory_ID"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                TypeId = Convert.ToInt32(reader["TypeId"]),
                                Phase = reader["Phase"].ToString(),
                                Sector = reader["Sector"].ToString(),
                                Block = reader["Block"].ToString(),
                                Number = reader["Number"].ToString(),
                                Amount = Convert.ToDecimal(reader["Amount"]),
                                Size_SqFt = Convert.ToDecimal(reader["Size_SqFt"]),
                                Description = reader["Description"].ToString(),
                                Booking_Amount = Convert.ToDecimal(reader["Booking_Amount"]),
                                Downpayment = Convert.ToDecimal(reader["Downpayment"]),
                                PlotCategory = new List<string> { reader["PlotCategory"].ToString() }

                            };

                            inventories.Add(inventory);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return inventories;
        }

        public List<SelectListItem> ListAllInventoryForDropdown(int categoryId, int typeId, int projectid)
        {
            List<Inventory> inventory = GetFilteredInventories(categoryId, typeId, projectid);
            List<SelectListItem> inventoriesdropdown = new List<SelectListItem>();
           
            
            foreach (var inventories in inventory)
            {
                string plotCategoryText = inventories.PlotCategory != null && inventories.PlotCategory.Any()
                    ? $" | {string.Join(", ", inventories.PlotCategory)}"
                    : string.Empty;

                string displayText = $"{inventories.Number} | {inventories.Size_SqFt}{plotCategoryText}";
                inventoriesdropdown.Add(new SelectListItem { Value = inventories.Inventory_ID.ToString(), Text = displayText });
            }


            return inventoriesdropdown;
        }



        public List<CreateSchedule> GetFilteredSchedulesFromDatabase(int categoryId, int typeId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("GetFilteredSchedulesFromDatabase", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@TypeID", typeId);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<CreateSchedule> schedule = new List<CreateSchedule>();
                        while (dr.Read())
                        {
                            schedule.Add(new CreateSchedule
                            {
                                createschedule_id = dr["createschedule_id"].ToString(),
                                Schedule_name = dr["Schedule_name"].ToString()
                            });
                        }
                        return schedule;
                    }
                }
            }
        }


        public List<SelectListItem> ListFilteredInventoryForDropdown(int categoryId, int typeId,  int projectid)
        {
            List<Inventory> inventories = GetFilteredInventories(categoryId, typeId, projectid);
            List<SelectListItem> inventoriesdropdown = new List<SelectListItem>();

            foreach (var inventory in inventories)
            {
                string displayText = $"{inventory.Number} | {inventory.Size_SqFt}";
                inventoriesdropdown.Add(new SelectListItem { Value = inventory.Inventory_ID.ToString(), Text = displayText });
            }

            return inventoriesdropdown;
        }

        //get inventory
        public List<Inventory> GetInventories()
        {
            List<Inventory> inventories = new List<Inventory>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetInventory", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Inventory inventory = new Inventory
                            {
                                Inventory_ID = Convert.ToInt32(reader["Inventory_ID"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                TypeId = Convert.ToInt32(reader["TypeId"]),
                                Phase = reader["Phase"].ToString(),
                                Sector = reader["Sector"].ToString(),
                                Block = reader["Block"].ToString(),
                                Number = reader["Number"].ToString(),
                                Amount = Convert.ToDecimal(reader["Amount"]),
                                Size_SqFt = Convert.ToDecimal(reader["Size_SqFt"]),
                                Description = reader["Description"].ToString(),
                                Booking_Amount = Convert.ToDecimal(reader["Booking_Amount"]),
                                Downpayment = Convert.ToDecimal(reader["Downpayment"])
                            };

                            inventories.Add(inventory);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return inventories;
        }


        public List<Registration> ListAllRegistrations()
        {
            List<Registration> registrations = new List<Registration>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRegistrationInfo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Registration registration = new Registration
                            {
                                Reg_Id = Convert.ToInt32(reader["Reg_Id"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                AppNumber = reader["AppNumber"].ToString(),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                Name = reader["Name"].ToString(),
                                Inventory_ID = Convert.ToInt32(reader["Inventory_Id"]),
                                Description = reader["Description"].ToString(),
                                Reg_date = Convert.ToDateTime(reader["Reg_date"])
                            };

                            registrations.Add(registration);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return registrations;
        }
        public List<string> ListAllRegistrationNumbers()
        {
            List<string> registrations = new List<string>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRegistrationNumbers", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string registrationNumber = reader["RegNumber"].ToString(); 
                            registrations.Add(registrationNumber);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return registrations;
        }



        public List<Registration> GetRegistrationByProjectFromDatabase(int ProjectId)
{
    List<Registration> registrations = new List<Registration>();
    SqlConnection connection = null;

    try
    {
        connection = new SqlConnection(cs);
        connection.Open();

        using (SqlCommand cmd = new SqlCommand("GetRegistrationListByProjectId", connection))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            // Add ProjectId parameter to the stored procedure
            cmd.Parameters.AddWithValue("@Project_Id", ProjectId);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Registration registration = new Registration
                    {
                        Reg_Id = Convert.ToInt32(reader["Reg_Id"]),
                        RegNumber = reader["RegNumber"].ToString(),
                        AppNumber = reader["AppNumber"].ToString(),
                        Cust_ID = reader["Cust_ID"] != DBNull.Value ? Convert.ToInt32(reader["Cust_ID"]) : 0,
                        Name = reader["Name"].ToString(),
                        Inventory_ID = reader["Inventory_Id"] != DBNull.Value ? Convert.ToInt32(reader["Inventory_Id"]) : 0,
                        Description = reader["Description"].ToString(),
                        Reg_date = Convert.ToDateTime(reader["Reg_date"])
                    };

                    registrations.Add(registration);
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("An error occurred: " + ex.Message);
    }
    finally
    {
        if (connection != null && connection.State == ConnectionState.Open)
        {
            connection.Close();
        }
    }

    return registrations;
}




        public int AddRegistration(RegistrationPaymentCommon registrationPaymentCommon, string regNumber)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                
                    con.Open();

                    // Now, add registration
                    using (SqlCommand registrationCommand = new SqlCommand("AddRegistration", con))
                    {
                        registrationCommand.CommandType = CommandType.StoredProcedure;

                        registrationCommand.Parameters.AddWithValue("@RegNumber", regNumber);
                        registrationCommand.Parameters.AddWithValue("@Project_Id", registrationPaymentCommon.registration.Project_Id);
                        registrationCommand.Parameters.AddWithValue("@AppNumber", (object)registrationPaymentCommon.registration.AppNumber ?? DBNull.Value);
                        registrationCommand.Parameters.AddWithValue("@Cust_ID", registrationPaymentCommon.registration.Cust_ID);
                        registrationCommand.Parameters.AddWithValue("@CategoryId", registrationPaymentCommon.registration.CategoryId);
                        registrationCommand.Parameters.AddWithValue("@TypeId", registrationPaymentCommon.registration.TypeId);
                        registrationCommand.Parameters.AddWithValue("@Inventory_Id", registrationPaymentCommon.registration.Inventory_ID);
                        registrationCommand.Parameters.AddWithValue("@Description", registrationPaymentCommon.registration.Description);
                        //registrationCommand.Parameters.AddWithValue("@DownPayment", registrationPaymentCommon.registration.DownPayment);
                        registrationCommand.Parameters.AddWithValue("@Reg_date", registrationPaymentCommon.registration.Reg_date);
                        registrationCommand.Parameters.AddWithValue("@CreatedBy", registrationPaymentCommon.registration.CreatedBy);
                        registrationCommand.Parameters.AddWithValue("@CreatedON", DateTime.Now);
                        registrationCommand.Parameters.AddWithValue("@Status", DBNull.Value);
                        registrationCommand.Parameters.AddWithValue("@Active", 1);
                        

                        result = registrationCommand.ExecuteNonQuery();

                    foreach (PaymentHistory paymentHistory in registrationPaymentCommon.paymentHistories)
                    {
                            SqlCommand paymentCommand = new SqlCommand("AddPaymentHistory", con) ;
                            paymentCommand.CommandType = CommandType.StoredProcedure;

                            paymentCommand.Parameters.AddWithValue("@Project_Id", paymentHistory.Project_Id);
                            paymentCommand.Parameters.AddWithValue("@Cust_ID", paymentHistory.Cust_ID);
                            paymentCommand.Parameters.AddWithValue("@RegNumber", regNumber);
                            paymentCommand.Parameters.AddWithValue("@PaymentType_Id", paymentHistory.PaymentType_Id);
                            paymentCommand.Parameters.AddWithValue("@Amount", paymentHistory.Amount);
                            paymentCommand.Parameters.AddWithValue("@PaymentDate", DBNull.Value); // Setting PaymentDate to NULL
                            paymentCommand.Parameters.AddWithValue("@CreatedBy", paymentHistory.CreatedBy);
                            paymentCommand.Parameters.AddWithValue("@DueDate", paymentHistory.DueDate);
                            paymentCommand.Parameters.AddWithValue("@Status", "UnPaid");
                            paymentCommand.Parameters.AddWithValue("@ExtraAmountReason", DBNull.Value);
                            paymentCommand.Parameters.AddWithValue("@Surcharge", 0);
                        // Execute the payment history stored procedure
                            result = paymentCommand.ExecuteNonQuery();
                        
                    }

                }

                UpdateInventoryStatus(registrationPaymentCommon.registration.Inventory_ID);
                bookingDb.UpdateBookingStatus(registrationPaymentCommon.registration.BookingId);
                   
                CustomerDb customerDb = new CustomerDb();
                Customer customer = customerDb.GetcustomerById(registrationPaymentCommon.registration.Cust_ID);

                DBAccess db = new DBAccess();

                // Get registration report details
                List<Report> registrationReport = db.GetRegistrationDetailsByIdforWelcomeReport(regNumber);
                string rootPath = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = Path.Combine(rootPath, "EmailAttachments", regNumber + "_attachment.pdf");
                SaveReportAsPdf(registrationReport, rootPath, filePath);


                string email = customer.Cust_Email;
                string body = "Dear " + customer.Cust_Fname + ' ' + customer.Cust_Lname + " you have successfully booked a new Inventory";
                string subject = "New Inventory";


                db.SendEmail(email, subject, body, filePath);


                //sending welcome report
                List<PaymentHistory> WelcomeReport = new List<PaymentHistory>();
                PaymentHistoryDb paymenthistorydb = new PaymentHistoryDb();
                WelcomeReport = paymenthistorydb.GetPaymentsForSpecificRegistrationNumberReport(regNumber);

                string rootPath2 = AppDomain.CurrentDomain.BaseDirectory;
                string filePath2 = Path.Combine(rootPath, "EmailAttachments", regNumber + "_Welcome.pdf");
                SaveWelcomeReportAsPdf(WelcomeReport, rootPath2, filePath2);


                string email2 = customer.Cust_Email;
                string body2 = "Dear " + customer.Cust_Fname + ' ' + customer.Cust_Lname + " We Welcome You to Your Dreams. Please Find The details attached below";
                string subject2 = "Welcome";


                db.SendEmail(email2, subject2, body2, filePath2);


            }




            return result;
        }



        private void SaveReportAsPdf(List<Report> registrationReport, string rootPath, string filePath)
        {
            using (ReportViewer reportViewer = new ReportViewer())
            {
                string reportPath = Path.Combine(rootPath, "Reports", "AllotmentReport.rdlc");
                reportViewer.LocalReport.ReportPath = reportPath;
                reportViewer.LocalReport.DataSources.Add(new ReportDataSource("WelcomeRegistrationDataSet", registrationReport));

                byte[] bytes = reportViewer.LocalReport.Render("PDF");
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    fs.Write(bytes, 0, bytes.Length);
                }
            }
        }


        
        private void SaveWelcomeReportAsPdf(List<PaymentHistory> WelcomeReport, string rootPath, string filePath)
        {
            using (ReportViewer reportViewer = new ReportViewer())
            {
                string reportPath = Path.Combine(rootPath, "Reports", "WelcomeReport.rdlc");
                reportViewer.LocalReport.ReportPath = reportPath;
                reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetPaymentsRegistration", WelcomeReport));

                byte[] bytes = reportViewer.LocalReport.Render("PDF");
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    fs.Write(bytes, 0, bytes.Length);
                }
            }
        }



        //update inventory status after successful registration
        public void UpdateInventoryStatus(int inventoryid)
        {
            SqlConnection con = null;

            try
            {
                con = new SqlConnection(cs);
                con.Open();

                using (SqlCommand command = new SqlCommand("UpdateInventoryStatus", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@inventory_id", inventoryid);

                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }



        //GetRegistrationById method for editing and deleting registration information

        public Registration GetRegistrationById(string RegNumber)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("GetRegistrationById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RegNumber", RegNumber);
                cmd.Parameters.AddWithValue("@PaymentType_Id", 1);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new Registration
                    {
                        Reg_Id = Convert.ToInt32(dr["Reg_Id"]),
                        Project_Id = Convert.ToInt32(dr["Project_Id"]),
                        RegNumber = dr["RegNumber"].ToString(),
                        AppNumber = dr["AppNumber"].ToString(),
                        Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                        CategoryId = Convert.ToInt32(dr["CategoryId"]),
                        TypeId = Convert.ToInt32(dr["TypeId"]),
                        Inventory_ID = Convert.ToInt32(dr["Inventory_ID"]),
                        inventoryname = dr["inventoryname"].ToString(),
                        Description = dr["Description"].ToString(),
                        DownPayment = Convert.ToInt32( dr["Amount"]),
                        Reg_date = Convert.ToDateTime(dr["Reg_date"])
                    };
                }
                else
                {
                    return null;
                }
            }
        }


        //update Registration 
        public int UpdateRegistration(Registration registration)
        {
            int i;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("UpdateRegistration", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@RegNumber", registration.RegNumber);
                    command.Parameters.AddWithValue("@Project_Id", registration.Project_Id);
                    command.Parameters.AddWithValue("@AppNumber", (object)registration.AppNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Cust_ID", registration.Cust_ID);
                    command.Parameters.AddWithValue("@CategoryId", registration.CategoryId);
                    command.Parameters.AddWithValue("@TypeId", registration.TypeId);
                    command.Parameters.AddWithValue("@Inventory_ID", registration.Inventory_ID);
                    command.Parameters.AddWithValue("@Description", registration.Description);
                    command.Parameters.AddWithValue("@DownPayment", registration.DownPayment);
                    command.Parameters.AddWithValue("@Reg_date", registration.Reg_date);
                    command.Parameters.AddWithValue("@ModifiedBy", registration.ModifiedBy);
                    command.Parameters.AddWithValue("ModifiedDATE", DateTime.Now);

                    i = command.ExecuteNonQuery();
                }
            }
            return i;
        }

    }
}
