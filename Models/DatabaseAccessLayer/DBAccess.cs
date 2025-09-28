using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Configuration;
using Property_Management_System.Models.Projects;
using System.Reflection;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Antlr.Runtime.Tree;
using System.Net.Mail;
using System.Web.Security;
using System.Web.Mvc;
using Microsoft.Reporting.WebForms;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing;

namespace Property_Management_System.Models.DatabaseAccessLayer
{
    public class DBAccess
    {
        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;
        string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;
        Logger log = new Logger();


        /***********************************************USER AUTHENTICATION************************************************************/

        public DateTime GetFailedLoginTime(string username)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = "SELECT FailedLoginTime FROM Authentication WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    
                    object result = cmd.ExecuteScalar();

                    
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDateTime(result);
                    }
                }
            }

            
            return DateTime.MinValue;
        }



        public bool IsValidUser(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();


                    // Check if LockTimer is less than the current time and update IsLocked accordingly
                    SqlCommand checkLockTimerCommand = new SqlCommand("UPDATE Authentication SET IsLocked = 0, LockTimer = NULL WHERE Username = @username AND LockTimer = NULL", con);
                    checkLockTimerCommand.Parameters.AddWithValue("username", username);
                    checkLockTimerCommand.ExecuteNonQuery();

                    con.Close();

                    string query = "SELECT COUNT(*) FROM Authentication WHERE Username = @username AND Password=@password AND IsLocked = 0";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("Username", username);
                        cmd.Parameters.AddWithValue("Password", password);
                        con.Open();
                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            // Successful login, reset failed login attempts and unlock the account
                            ResetFailedLoginAttempts(username);



                            // Update the LastLoginDate for the user
                            SqlCommand updateLastLoginCmd = new SqlCommand("UPDATE Authentication SET LastLoginDate = @LoginDate WHERE Username = @username", con);
                            updateLastLoginCmd.Parameters.AddWithValue("@LoginDate", DateTime.Now);
                            updateLastLoginCmd.Parameters.AddWithValue("@username", username);
                            updateLastLoginCmd.ExecuteNonQuery();


                            return true;
                        }
                        else
                        {
                            DateTime failedlogindatetime = GetFailedLoginTime(username);
                            DateTime failedlogintimeplus5minutes = failedlogindatetime.AddMinutes(5);
                            if(failedlogindatetime == DateTime.MinValue || failedlogintimeplus5minutes < DateTime.Now)
                            {
                                using (SqlConnection connection = new SqlConnection(cs))
                                {
                                connection.Open();

                                    using (SqlCommand updateattemptsCommand = new SqlCommand("UPDATE Authentication SET FailedLoginAttempts = 1, FailedLoginTime = GETDATE() WHERE Username = @username AND LockTimer IS NULL", connection))
                                    {
                                        updateattemptsCommand.Parameters.AddWithValue("@username", username);
                                        updateattemptsCommand.ExecuteNonQuery();
                                    }
                                }
                            }   
                            else if(failedlogintimeplus5minutes > DateTime.Now)
                            {
                                // Failed login attempt, increment the failed login attempts
                                IncrementFailedLoginAttempts(username);
                                
                            }

                        }
                    }
                
                }
            return false;
        }



        private void IncrementFailedLoginAttempts(string username)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();



                // Fetch the current number of failed login attempts and the lock timer
                SqlCommand selectCommand = new SqlCommand("SELECT FailedLoginAttempts, LockTimer, FailedLoginTime FROM Authentication WHERE Username = @username", con);
                selectCommand.Parameters.AddWithValue("username", username);

                using (SqlDataReader reader = selectCommand.ExecuteReader())
                {
                        if (reader.Read())
                        {
                            int currentAttempts = reader.GetInt32(0);
                            DateTime? lockTimer = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);

                            // Define your lockout policy (e.g., maximum attempts)
                            int maxFailedAttempts = 3;

                            // Close the DataReader
                            reader.Close();

                            if (currentAttempts < maxFailedAttempts - 1)
                            {
                                // Increment the failed login attempts
                                SqlCommand updateCommand = new SqlCommand("UPDATE Authentication SET FailedLoginAttempts = @attempts WHERE Username = @username", con);
                                updateCommand.Parameters.AddWithValue("attempts", currentAttempts + 1);
                                updateCommand.Parameters.AddWithValue("username", username);
                                updateCommand.ExecuteNonQuery();
                            }
                            else
                            {
                                // Lock the account and set the lock timer to 30 minutes from now
                                DateTime lockExpiration = DateTime.Now;
                                SqlCommand updateCommand = new SqlCommand("UPDATE Authentication SET FailedLoginAttempts = @attempts, IsLocked = 1, LockTimer = @lockExpiration WHERE Username = @username", con);
                                updateCommand.Parameters.AddWithValue("attempts", maxFailedAttempts);
                                updateCommand.Parameters.AddWithValue("lockExpiration", lockExpiration);
                                updateCommand.Parameters.AddWithValue("username", username);
                                updateCommand.ExecuteNonQuery();
                            }
                        }
                    
                }

            }
        }




        private void ResetFailedLoginAttempts(string username)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Reset the failed login attempts and unlock the account
                SqlCommand updateCommand = new SqlCommand("UPDATE Authentication SET FailedLoginAttempts = 0, IsLocked = 0, FailedLoginTime = NULL  WHERE Username = @username", con);
                updateCommand.Parameters.AddWithValue("username", username);
                updateCommand.ExecuteNonQuery();
            }
        }




        public bool IsAccountLocked(string username)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT IsLocked, LockTimer FROM Authentication WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool isLocked = (bool)reader["IsLocked"];


                            // Check if the account is locked and the lock timer has not expired
                            if (isLocked)
                            {
                                return true; // Account is locked
                            }
                        }
                    }
                }
            }

            return false; // Account is not locked
        }


        public int getuserIdByUserName(string username)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string query = "SELECT User_Id FROM Authentication WHERE UserName = @UserName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserName", username);
                    int userId = (int)cmd.ExecuteScalar();
                    return userId;
                }
            }
        }


        /***********************************************USER AUTHENTICATION************************************************************/


        public DataTable GetUserDetailsAuth(string user, string password)
        {

            log.LogCreation("Entering Method GetUserDetailsAuth", "Info");
            DataTable dt = new DataTable();


            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand("SP_Authentication", con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Username", user);
                    com.Parameters.AddWithValue("@Password", password);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    da.Fill(dt);
                    con.Close();
                }
                catch (Exception ex)
                {
                    log.LogCreation("GetUserDetailsAuth::User=" + user + "::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }

            return dt;
        }

        public DataTable GetUserDetails(int UserID)
        {

            log.LogCreation("Entering Method GetUserDetails", "Info");
            DataTable dt = new DataTable();


            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand("SP_GetUserDetails", con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@UserID", UserID);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    da.Fill(dt);
                    con.Close();
                }
                catch (Exception ex)
                {
                    log.LogCreation("GetUserDetailsAuth::User=" + UserID + "::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }

            return dt;
        }

        public int CreateProject(Project Project)
        {
            log.LogCreation("Entering Method CreateProject", "Info");
            int i = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();

                    SqlCommand com = new SqlCommand("SP_CreateProject", con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Project_Name", Project.Project_Name);
                    com.Parameters.AddWithValue("@Project_Location", Project.Project_Location);
                    com.Parameters.AddWithValue("@Project_City", Project.Project_City);
                    com.Parameters.AddWithValue("@StartingDate", Project.StartingDate);
                    com.Parameters.AddWithValue("@Project_Description", Project.Project_Description);
                    com.Parameters.AddWithValue("@CreatedBy", Project.CreatedBy);

                    i = com.ExecuteNonQuery();
                    con.Close();

                    
                }
                catch (Exception ex)
                {
                    log.LogCreation("CreateProject::" + Project.Project_Name + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }
            return i;
        }


        public int AddPhase(PhaseModel ObjPhase)
        {
            log.LogCreation("Entering Method AddPhase", "Info");
            int i = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();

                    SqlCommand com = new SqlCommand("SP_AddPhase", con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@PhaseName", Encode(ObjPhase.PhaseName));
                    com.Parameters.AddWithValue("@PhaseDescription", Encode(ObjPhase.PhaseDescription));
                    com.Parameters.AddWithValue("@ProjectId", ObjPhase.ProjectId);
                    com.Parameters.AddWithValue("@CreatedBy", ObjPhase.CreatedBy);

                    i = com.ExecuteNonQuery();
                    con.Close();


                }
                catch (Exception ex)
                {
                    log.LogCreation("AddPhase::" + ObjPhase.PhaseName + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }
            return i;
        }



        public int UpdatePhase(PhaseModel ObjPhase)
        {
            log.LogCreation("Entering Method UpdatePhase", "Info");
            int i = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();

                    SqlCommand com = new SqlCommand("SP_UpdatePhase", con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@PhaseId", ObjPhase.PhaseId);
                    com.Parameters.AddWithValue("@PhaseName", ObjPhase.PhaseName);
                    com.Parameters.AddWithValue("@PhaseDescription", ObjPhase.PhaseDescription);
                    com.Parameters.AddWithValue("@ProjectId", ObjPhase.ProjectId);
                    com.Parameters.AddWithValue("@ModifiedBy", ObjPhase.ModifiedBy);

                    i = com.ExecuteNonQuery();
                    con.Close();


                }
                catch (Exception ex)
                {
                    log.LogCreation("UpdatePhase::" + ObjPhase.PhaseName + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }
            return i;
        }





        public List<PhaseModel> LoadPhaseData()
        {
            List<PhaseModel> lst = new List<PhaseModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand com = new SqlCommand("SP_LoadPhaseData", con);
                com.CommandType = CommandType.StoredProcedure;
                SqlDataReader rdr = com.ExecuteReader();
                while (rdr.Read())
                {
                    lst.Add(new PhaseModel
                    {
                        PhaseId = Convert.ToInt32(rdr["Phase_Id"]),
                        PhaseName = rdr["PhaseName"].ToString(),
                        PhaseDescription = rdr["PhaseDescription"].ToString(),
                        ProjectId = rdr["Project_Id"].ToString(),
                        ProjectName = rdr["Project_Name"].ToString(),
                        CreatedBy = rdr["CreatedBy"].ToString(),
                    });
                }
                return lst;
            }
        }

        public List<ProjectModel> GetProjectList()
        {
            List<ProjectModel> lst = new List<ProjectModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand com = new SqlCommand("SP_GetAllProjects", con);
                com.CommandType = CommandType.StoredProcedure;
                SqlDataReader rdr = com.ExecuteReader();
                while (rdr.Read())
                {
                    lst.Add(new ProjectModel
                    {
                        ProjectId = rdr["Project_Id"].ToString(),
                        ProjectName = Decode(rdr["Project_Name"].ToString()),

                    });
                }
                return lst;
            }
        }


        public DataTable GetAllProjects()
        {

            log.LogCreation("Entering Method GetAllProjects :: ", "Info");
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SP_GetAllProjects", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                catch (Exception ex)
                {
                    log.LogCreation("GetAllProjects::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }



            return dt;
        }

        public List<CreateSchedule> GetSchedulesFromDatabase()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT createschedule_id, Schedule_name FROM tbl_createschedule", con))
                {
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


        public List<Project> GetProjectsFromDatabase()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Project_Id, Project_Name FROM tbl_Projects", con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<Project> projects = new List<Project>();
                        while (dr.Read())
                        {
                            projects.Add(new Project
                            {
                                Project_Id = Convert.ToInt32( dr["Project_Id"]),
                                Project_Name = dr["Project_Name"].ToString()
                            });
                        }
                        return projects;
                    }
                }
            }
        }


        public List<Inventory> GetInventoryByProjectFromDatabase(int projectId)
        {
            List<Inventory> inventoryList = new List<Inventory>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DisplayInventoryByProject", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Project_Id", projectId);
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


        //getting the filrecords from db using project id

        public List<FileRecords> GetFilerecordsByProjectFromDatabase(int projectId)
        {
            List<FileRecords> filerecords = new List<FileRecords>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("GetFilesByProject", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Project_Id", projectId);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            filerecords.Add(new FileRecords
                            {
                                SrNo = Convert.ToInt32(dr["SrNo"]),
                                FileName = dr["FileName"].ToString(),
                                
                            });
                        }
                    }
                }
            }
            return filerecords;
        }


        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++PAYMENT HISTORY DB METHODS++++++++++++++++++++++++++++++++++++++++++++++++++++



        public int GetTotalAmountRegNumber(string regNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("TotalAmountForRegNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@regNumber", regNumber);

                        var totalAmount = (int)cmd.ExecuteScalar();
                        return totalAmount;
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetTotalAmount: {ex.Message}");
                throw;
            }
        }



        public int GetPaidAmountForRegNumber(string regNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("GetPaidAmountForRegNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@regNumber", regNumber);

                        var totalpaidAmount = (int)cmd.ExecuteScalar();
                        return totalpaidAmount;
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetTotalAmountPaid: {ex.Message}");
                throw;
            }
        }



        //GETTING remaining amount to be paid for specific regNumber

        public int GetRemainingAmountForRegNumber(string regNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("GetRemainingAmountForRegNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@regNumber", regNumber);

                        var remainingAmountToBePaid = (int)cmd.ExecuteScalar();
                        return remainingAmountToBePaid;
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception, log it, or return an error response
                Console.WriteLine($"Exception in GetRemainingAmountToBePaid: {ex.Message}");
                throw;
            }
        }



        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++PAYMENT HISTORY DB METHODS++++++++++++++++++++++++++++++++++++++++++++++++++++






        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++PAYMENT SCHEDULE DB METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++

        public List<PaymentsSchedule> GetPaymentDetailsBySchedule(string createschedule_id)
        {
            List<PaymentsSchedule> paymentDetailsList = new List<PaymentsSchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("GetPaymentDetailsBySchedule", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@createschedule_id", createschedule_id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PaymentsSchedule paymentDetail = new PaymentsSchedule
                            {
                                paymenttype_id = Convert.ToInt32(reader["paymenttype_id"]),
                                Amount = Convert.ToInt32(reader["Amount"]),
                                MonthsGap = Convert.ToInt32(reader["MonthsGap"]),
                                TotalInstallments = Convert.ToInt32(reader["TotalInstallments"]),
                                TotalAmounttobePaid = Convert.ToInt32(reader["TotalAmounttobePaid"])
                            };

                            paymentDetailsList.Add(paymentDetail);
                        }
                    }
                }
            }

            return paymentDetailsList;
        }





        /**********************************************************/
        public List<PaymentType> GetPaymentTypesFromDatabase()
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT PaymentType_Id, PaymentType_Name FROM tbl_PaymentType", con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<PaymentType> types = new List<PaymentType>();
                        while (dr.Read())
                        {
                            types.Add(new PaymentType
                            {
                                PaymentType_Id = Convert.ToInt32(dr["PaymentType_Id"]),
                                PaymentType_Name = dr["PaymentType_Name"].ToString()
                            });
                        }
                        return types;
                    }
                }
            }
        }





        public string GenerateScheuleNumber()
        {


            // Sample logic (customize as needed):
            string uniqueIdentifier = Guid.NewGuid().ToString("N").Substring(0, 6);
            string registrationNumber = DateTime.Now.ToString("yyyyMMdd") + uniqueIdentifier;

            return registrationNumber;
        }


        public int InsertPaymentSchedule(PaymentScheduleCommon psc, string sch_num)
        {
            log.LogCreation("Entering Method InsertPaymentSchedule", "Info");
            int i = 0;



            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Insert_CreatePayment", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("createschedule_id", sch_num);
                    cmd.Parameters.AddWithValue("Schedule_name", psc.createSchedule.Schedule_name);
                    cmd.Parameters.AddWithValue("description", psc.createSchedule.description);
                    cmd.Parameters.AddWithValue("TotalAmount", psc.createSchedule.TotalAmount);
                    cmd.Parameters.AddWithValue("CategoryId", psc.createSchedule.CategoryId);
                    cmd.Parameters.AddWithValue("TypeId", psc.createSchedule.TypeId);

                    i = cmd.ExecuteNonQuery();

                    foreach (PaymentsSchedule ps in psc.paymentsSchedules)
                    {
                        SqlCommand cmd2 = new SqlCommand("Insert_PaymentScheduleDetails", con);
                        cmd2.CommandType = CommandType.StoredProcedure;
                        cmd2.Parameters.AddWithValue("paymenttype_id", ps.paymenttype_id);
                        cmd2.Parameters.AddWithValue("Amount", ps.Amount);
                        cmd2.Parameters.AddWithValue("MonthsGap", ps.MonthsGap);
                        cmd2.Parameters.AddWithValue("createschedule_id", sch_num);
                        cmd2.Parameters.AddWithValue("TotalInstallments", ps.TotalInstallments);
                        cmd2.Parameters.AddWithValue("TotalAmounttobePaid", ps.TotalAmounttobePaid);
                        i = cmd2.ExecuteNonQuery();
                    }
                    con.Close();


                }
                catch (Exception ex)
                {
                    log.LogCreation("Insert_createPaymentSchedule::ItemPart::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }

            //using (SqlConnection con2 = new SqlConnection(cs))
            //{
            //    try
            //    {
            //        con2.Open();


            //    }
            //    catch (Exception ex)
            //    {
            //        log.LogCreation("InsertExpense::ItemPart::" +  ex.Message, "Error");
            //    }
            //    finally
            //    {
            //        con2.Close();
            //    }
            //}
            return i;
        }

        //List All Refunds
        public List<CreateSchedule> GetScheduleList()
        {
            List<CreateSchedule> schedulelist = new List<CreateSchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetScheduleList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CreateSchedule schedule = new CreateSchedule
                            {
                                createschedule_id = reader["createschedule_id"].ToString(),
                                Schedule_name = reader["Schedule_name"].ToString(),
                                description = reader["description"].ToString(),
                                TotalAmount = Convert.ToInt32(reader["TotalAmount"]),
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                TypeId = Convert.ToInt32(reader["TypeId"]),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                            };

                            schedulelist.Add(schedule);
                        }
                    }
                }
            }

            return schedulelist;
        }


        //Deactive users
        public int DeactivateScheduleStatus(string scheduleId)
        {
            log.LogCreation("Entering Method DeactivateScheduleStatus", "Info");
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("DeactivateScheduleStatus", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Parameters
                        command.Parameters.AddWithValue("@createschedule_id", scheduleId);

                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception (Replace with your logging mechanism)
                Console.WriteLine($"Error deactivating user status: {ex.Message}");
            }

            return result;
        }


        //_______________________+++++++++++++++++++++++++++++PAYMENT SCHEDULE DB METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++





        //_______________________+++++++++++++++++++++++++++++EMAIL+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++




        public string SendEmail(string email, string subject, string body, string attachmentFilePath)
        {
            string result = string.Empty;
            try
            {
                string from = "pms.mirpur@gmail.com";
                string to = email;
                string emailSubject = subject;
                string emailBody = body;

                MailMessage message = new MailMessage(from, to, emailSubject, emailBody);

                if (!string.IsNullOrEmpty(attachmentFilePath) && File.Exists(attachmentFilePath))
                {
                    System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(attachmentFilePath);
                    message.Attachments.Add(attachment);
                }

                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential("pms.mirpur@gmail.com", "kllc oqhp ecdp ezxr");
                client.Send(message);

                result = "Email has been sent successfully";
            }
            catch (Exception ex)
            {
                result = ex.StackTrace;
            }

            return result;
        }

        //_______________________+++++++++++++++++++++++++++++EMAIL+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


        //_______________________+++++++++++++++++++++++++++++WALLET DB METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        public int AddNewPaymentToWallet(WalletDetails walletDetails)
        {
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand paymentCommand = new SqlCommand("AddAmountToWallet", con);
                    paymentCommand.CommandType = CommandType.StoredProcedure;

                    paymentCommand.Parameters.AddWithValue("@Cust_ID", walletDetails.Cust_ID);
                    paymentCommand.Parameters.AddWithValue("@Amount", walletDetails.Amount);
                    paymentCommand.Parameters.AddWithValue("@Description", walletDetails.Description);
                    paymentCommand.Parameters.AddWithValue("@Medium", walletDetails.Medium);
                    paymentCommand.Parameters.AddWithValue("@BankName", walletDetails.BankName);
                    paymentCommand.Parameters.AddWithValue("@CheckNumber", walletDetails.Check_Number);
                    if (walletDetails.CheckDate == DateTime.MinValue)
                    {
                        paymentCommand.Parameters.AddWithValue("@CheckDate", DBNull.Value);
                    }
                    else
                    {
                        paymentCommand.Parameters.AddWithValue("@CheckDate", walletDetails.CheckDate);
                    }
                    paymentCommand.Parameters.AddWithValue("@CreatedBy", walletDetails.CreatedBy);
                    //paymentCommand.Parameters.AddWithValue("@Status", "UnPaid");
                    //paymentCommand.Parameters.AddWithValue("@ExtraAmountReason", paymentHistory.ExtraAmountReason);


                    result = paymentCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return result;
        }



        //List All Refunds
        public List<Wallet> GetWalletList()
        {
            List<Wallet> WalletList = new List<Wallet>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetWalletList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Wallet wallet = new Wallet
                            {
                                Wallet_Id = reader["Wallet_Id"].ToString(),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                Name = reader["Name"].ToString(),
                                WalletAmount = Convert.ToInt32(reader["WalletAmount"]),
                                createdOn = Convert.ToDateTime(reader["createdOn"]),
                            };

                            WalletList.Add(wallet);
                        }
                    }
                }
            }

            return WalletList;
        }




        //_______________________+++++++++++++++++++++++++++++WALLET DB METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++














        //_______________________+++++++++++++++++++++++++++++TRANSFER INVENTORY MATHODS++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        public int TransferInventoryToOtherCustomer(Transfer transferInventory)
        {
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand command = new SqlCommand("TransferInventoryToOtherCustomer", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        
                        command.Parameters.AddWithValue("@RegNumber", transferInventory.RegNumber);
                        command.Parameters.AddWithValue("@Transfer_From", transferInventory.Transfer_From);
                        command.Parameters.AddWithValue("@Transfer_To", transferInventory.Transfer_To);
                        command.Parameters.AddWithValue("@Project_Id", transferInventory.Project_Id);
                        command.Parameters.AddWithValue("@Transfer_Fee", transferInventory.Transfer_Fee);
                        DateTime selectedDate = transferInventory.Transfer_Date;
                        DateTime currentDate = DateTime.Now;

                        // Combine the date part from the selected date and the time part from the current time
                        DateTime combinedDateTime = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, currentDate.Hour, currentDate.Minute, currentDate.Second);

                        // Add the modified date to the command parameters
                        command.Parameters.AddWithValue("@Transfer_Date", combinedDateTime);
                        command.Parameters.AddWithValue("@Transfered_By", transferInventory.Transfered_By);

                       
                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return result;
        }





        public Transfer ReteriveInformationForRegNumber_Transfer(string regNumber)
        {
            Transfer infoRegNumber_Transfer = null;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ReteriveInformationForRegNumber_Transfer", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        infoRegNumber_Transfer = new Transfer
                        {
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            Name = dr["Name"].ToString(),
                            RegNumber = dr["RegNumber"].ToString(),
                         
                            Project_Id = Convert.ToInt32(dr["Project_Id"])
                        };
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return infoRegNumber_Transfer;
        }



        //List All Transfers
        public List<Transfer> GetTransferList()
        {
            List<Transfer> transferList = new List<Transfer>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetTransferList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Transfer transfer = new Transfer
                            {
                                Transfer_Id = Convert.ToInt32(reader["Transfer_Id"]),
                                RegNumber = reader["RegNumber"].ToString(),
                               
                                Transfer_From_Name = reader["Transfer_From_Name"].ToString(),
                              
                                Transfer_To_Name = reader["Transfer_To_Name"].ToString(),
                                Transfer_Fee = Convert.ToInt32(reader["Transfer_Fee"]),
                                Transfer_Date = Convert.ToDateTime(reader["Transfer_Date"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                Transfered_By = reader["Transfered_By"].ToString()
                            };

                            transferList.Add(transfer);
                        }
                    }
                }
            }

            return transferList;
        }


        // Method to get transfer details from the database using stored procedure
        public Transfer GetTransferDetailsById(int transferId)
        {
            Transfer transferDetails = new Transfer();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetTransferDetailsById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Transfer_Id", transferId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Populate existing properties
                            transferDetails.Transfer_Id = Convert.ToInt32(reader["Transfer_Id"]);
                            transferDetails.RegNumber = reader["RegNumber"].ToString();
                            transferDetails.Transfer_From_Name = reader["Transfer_From_Name"].ToString();
                            transferDetails.Transfer_From = Convert.ToInt32(reader["Transfer_From"]);
                            transferDetails.Transfer_To = Convert.ToInt32(reader["Transfer_To"]);
                            transferDetails.Transfer_To_Name = reader["Transfer_To_Name"].ToString();
                            transferDetails.Transfer_Fee = Convert.ToInt32(reader["Transfer_Fee"]);
                            transferDetails.Transfer_Date = Convert.ToDateTime(reader["Transfer_Date"]);
                            transferDetails.Project_Id = Convert.ToInt32(reader["Project_Id"]);
                            transferDetails.Transfered_By = reader["Transfered_By"].ToString();

                            // Populate new properties for profile picture
                            transferDetails.Transfer_From_Profile_Path = reader["Transfer_From_Profile_Path"].ToString();
                            transferDetails.Transfer_From_Profile_Name = reader["Transfer_From_Profile_Name"].ToString();
                            transferDetails.Transfer_To_Profile_Name = reader["Transfer_To_Profile_Name"].ToString();

                        }
                    }
                }
            }

            return transferDetails;
        }


        // Method to get transfer details from the database using stored procedure
        public List<Transfer> GetTransferDetailsById_Print(int transferId)
        {
            List<Transfer> transferList = new List<Transfer>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetTransferDetailsById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Transfer_Id", transferId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Transfer transferDetails = new Transfer
                            {
                                Transfer_Id = Convert.ToInt32(reader["Transfer_Id"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                Transfer_From_Name = reader["Transfer_From_Name"].ToString(),
                                Transfer_From = Convert.ToInt32(reader["Transfer_From"]),
                                Transfer_To = Convert.ToInt32(reader["Transfer_To"]),
                                Transfer_To_Name = reader["Transfer_To_Name"].ToString(),
                                Transfer_Fee = Convert.ToInt32(reader["Transfer_Fee"]),
                                Transfer_Date = Convert.ToDateTime(reader["Transfer_Date"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                Transfered_By = reader["Transfered_By"].ToString(),

                                // Populate new properties for profile picture
                                Transfer_From_Profile_Path = reader["Transfer_From_Profile_Path"].ToString(),
                                Transfer_From_Profile_Name = reader["Transfer_From_Profile_Name"].ToString(),
                                Transfer_To_Profile_Name = reader["Transfer_To_Profile_Name"].ToString(),
                            };

                            transferList.Add(transferDetails);
                        }
                    }
                }
            }

            return transferList;
        }


        public Customer GetCustomerDetailsById(int custId)
        {
            Customer customerDetails = new Customer();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetCustomerDetailsById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Cust_ID", custId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Populate customer details
                            customerDetails.Cust_ID = Convert.ToInt32(reader["Cust_ID"]);
                            customerDetails.Cust_Fname = reader["Cust_Fname"].ToString();
                            customerDetails.Cust_Lname = reader["Cust_Lname"].ToString();
                            customerDetails.Cust_CNIC = reader["Cust_CNIC"].ToString();
                            customerDetails.Cust_Email = reader["Cust_Email"].ToString();
                            customerDetails.Cust_Phone = reader["Cust_Phone"].ToString();
                        }
                    }
                }
            }

            return customerDetails;
        }



        //get transfer list by project id



        public List<Transfer> GetTransferListByProject(int ProjectId)
        {
            List<Transfer> transferlist = new List<Transfer>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetTransferListByProjectId", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add ProjectId parameter to the stored procedure
                    cmd.Parameters.AddWithValue("@Project_Id", ProjectId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Transfer transfer = new Transfer
                            {
                                Transfer_Id = Convert.ToInt32(reader["Transfer_Id"]),
                                RegNumber = reader["RegNumber"].ToString(),

                                Transfer_From_Name = reader["Transfer_From_Name"].ToString(),

                                Transfer_To_Name = reader["Transfer_To_Name"].ToString(),
                                Transfer_Fee = Convert.ToInt32(reader["Transfer_Fee"]),
                                Transfer_Date = Convert.ToDateTime(reader["Transfer_Date"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                Transfered_By = reader["Transfered_By"].ToString()
                            };

                            transferlist.Add(transfer);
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

            return transferlist;
        }



        //_______________________+++++++++++++++++++++++++++++TRANSFER INVENTORY MATHODS++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        //_______________________+++++++++++++++++++++++++++++Refund INVENTORY MATHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        public Refund ReteriveInformationForRegNumber_ReFund(string regNumber)
        {
            Refund infoRegNumber_Refund = null;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ReteriveInformationForRegNumber_refund", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        infoRegNumber_Refund = new Refund
                        {
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            Name = dr["Name"].ToString(),
                            RegNumber = dr["RegNumber"].ToString(),
                            Inventory_Id = Convert.ToInt32(dr["Inventory_Id"]), 
                            Project_Id = Convert.ToInt32(dr["Project_Id"])
                        };
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return infoRegNumber_Refund;
        }



        public int ReFundInventoryAndCancelInventory(Refund refundInventory , string username)
        {
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand command = new SqlCommand("ReFundInventoryAndCancelInventory", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;


                        command.Parameters.AddWithValue("@RegNumber", refundInventory.RegNumber);
                        command.Parameters.AddWithValue("@Cust_ID", refundInventory.Cust_ID);
                        command.Parameters.AddWithValue("@inventory_id", refundInventory.Inventory_Id);
                        command.Parameters.AddWithValue("@Refund_Amount", refundInventory.Refund_Amount);
                        command.Parameters.AddWithValue("@Refund_Fee", refundInventory.Refund_Fee);
                        command.Parameters.AddWithValue("@Project_Id", refundInventory.Project_Id);
                        command.Parameters.AddWithValue("@Active", 5);
                        command.Parameters.AddWithValue("@depositedBy", username);
                        
                        //
                        DateTime selectedDate = refundInventory.Refund_Date;
                        DateTime currentDate = DateTime.Now;

                        // Combine the date part from the selected date and the time part from the current time
                        DateTime combinedDateTime = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, currentDate.Hour, currentDate.Minute, currentDate.Second);

                        // Add the modified date to the command parameters
                        command.Parameters.AddWithValue("@Refund_Date", combinedDateTime);
                        command.Parameters.AddWithValue("@Refunded_By", refundInventory.Refunded_By);


                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return result;
        }



        //List All Refunds
        public List<Refund> GetReFundList()
        {
            List<Refund> refundList = new List<Refund>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetRefundList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Refund refund = new Refund
                            {
                                Refund_Id = Convert.ToInt32(reader["Refund_Id"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                Name = reader["Name"].ToString(),   
                                Refund_Amount = Convert.ToInt32(reader["Refund_Amount"]),
                                Refund_Fee = Convert.ToInt32(reader["Refund_Fee"]),
                                Refund_Date = Convert.ToDateTime(reader["Refund_Date"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                Refunded_By = reader["Refunded_By"].ToString()
                            };

                            refundList.Add(refund);
                        }
                    }
                }
            }

            return refundList;
        }





        //get Refund list by project id



        public List<Refund> GetRefundListByProjectId(int ProjectId)
        {
            List<Refund> refundlist = new List<Refund>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRefundListByProjectId", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add ProjectId parameter to the stored procedure
                    cmd.Parameters.AddWithValue("@Project_Id", ProjectId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Refund refund = new Refund
                            {
                                Refund_Id = Convert.ToInt32(reader["Refund_Id"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                Name = reader["Name"].ToString(),
                                Refund_Amount = Convert.ToInt32(reader["Refund_Amount"]),
                                Refund_Fee = Convert.ToInt32(reader["Refund_Fee"]),
                                Refund_Date = Convert.ToDateTime(reader["Refund_Date"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                Project_Name = reader["Project_Name"].ToString(),
                                Refunded_By = reader["Refunded_By"].ToString()
                            };

                            refundlist.Add(refund);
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

            return refundlist;
        }




        //_______________________+++++++++++++++++++++++++++++Refund INVENTORY METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++






        //_______________________+++++++++++++++++++++++++++++Customer METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


        public List<Customer> GetCustomerFilesTypesFromDatabase()
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Cust_UploadFileId, Cust_UploadFileName FROM tbl_Cust_UploadFilesLOV", con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<Customer> custfilestypeslist = new List<Customer>();
                        while (dr.Read())
                        {
                            custfilestypeslist.Add(new Customer
                            {
                                Cust_UploadFileId = Convert.ToInt32(dr["Cust_UploadFileId"]),
                                Cust_UploadFileName = dr["Cust_UploadFileName"].ToString()
                            });
                        }
                        return custfilestypeslist;
                    }
                }
            }
        }



        public int InsertTempAttachment(int custId, string uploadedBy, string fileName, int fileType, string genFilename, string path)
        {
            log.LogCreation("Entering Method InsertTempAttachment", "Info");
            int i = 0;
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand("INSERT INTO tbl_UploadFiles (Cust_ID, FileName, FileType, UploadedBy, UploadedAt) VALUES (@Cust_ID, @FileName, @FileType, @UploadedBy, GETDATE())", con);
                    com.Parameters.AddWithValue("@Cust_ID", custId);
                    com.Parameters.AddWithValue("@FileName", fileName);
                    com.Parameters.AddWithValue("@FileType", fileType);
                    com.Parameters.AddWithValue("@UploadedBy", uploadedBy);

                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    log.LogCreation("InsertTempAttachment::Request=" + custId + "::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }

            return i;
        }


      public int UploadCustomersDataToDb(string fileName, string fpath, int fileType, int custid, string username)
      {
            log.LogCreation("Entering Method UploadRegistrationDataToDb", "Info");
            int i = 0;
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand("InsertUploadFile", con);
                    com.CommandType = CommandType.StoredProcedure;

                    com.Parameters.AddWithValue("@Cust_ID", custid);
                    com.Parameters.AddWithValue("@FileName", fileName);
                    com.Parameters.AddWithValue("@FileType", fileType);
                    com.Parameters.AddWithValue("@UploadedBy", username);
                    com.Parameters.AddWithValue("@FolderPath", fpath);

                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    log.LogCreation("InsertTempAttachment::Request=" + "::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }


            return i;
        }




        public List<Customer> GetAttachmentsByCustomerId(int custId)
        {
            List<Customer> attachments = new List<Customer>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM tbl_UploadFiles WHERE Cust_ID = @CustId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustId", custId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer attachment = new Customer
                            {
                                UploadFileId = Convert.ToInt32(reader["UploadFileId"]),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                FileName = Convert.ToString(reader["FileName"]),
                                FileType = Convert.ToInt32(reader["FileType"]),

                            };

                            attachments.Add(attachment);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }

            return attachments;
        }

        public Customer GetAttachmentById(int fileId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM tbl_UploadFiles WHERE UploadFileId = @FileId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer
                            {
                                UploadFileId = Convert.ToInt32(reader["UploadFileId"]),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                FileName = Convert.ToString(reader["FileName"]),
                                FileType = Convert.ToInt32(reader["FileType"]),
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }

            return null;
        }


        public void UpdateFile(int fileId, string newFileName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tbl_UploadFiles SET FileName = @NewFileName WHERE UploadFileId = @FileId", con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.Parameters.AddWithValue("@NewFileName", newFileName);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }
        }

        public void UpdateFileDetails(int fileId, string newFileName, int fileType)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tbl_UploadFiles SET FileName = @NewFileName, FileType = @FileType WHERE UploadFileId = @FileId", con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.Parameters.AddWithValue("@NewFileName", newFileName);
                    cmd.Parameters.AddWithValue("@FileType", fileType);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }
        }


        public Customer GetFileDetailsById(int fileId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM tbl_UploadFiles WHERE UploadFileId = @FileId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer
                            {
                                UploadFileId = Convert.ToInt32(reader["UploadFileId"]),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                FileName = Convert.ToString(reader["FileName"]),
                                FileType = Convert.ToInt32(reader["FileType"]),

                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception (log, throw, etc.)
                }
            }

            return null;
        }





        //_______________________+++++++++++++++++++++++++++++Customer METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++









        //_______________________+++++++++++++++++++++++++++++Registration METHODS++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


        public int UploadRegistrationDataToDb(string fileName, string fpath, int fileType, string regNumber, string username)
        {
            log.LogCreation("Entering Method UploadRegistrationDataToDb", "Info");
            int i = 0;
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand("UploadRegistrationData", con);
                    com.CommandType = CommandType.StoredProcedure;

                    com.Parameters.AddWithValue("@RegNumber", regNumber);
                    com.Parameters.AddWithValue("@FileName", fileName);
                    com.Parameters.AddWithValue("@FolderPath", fpath);
                    com.Parameters.AddWithValue("@FileType", fileType);
                    com.Parameters.AddWithValue("@UploadedBy", username);

                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    log.LogCreation("InsertTempAttachment::Request=" + "::" + ex.Message, "Error");
                }
                finally
                {
                    con.Close();
                }
            }

            return i;
        }



        public List<Registration> GetRegistrationFilesTypesFromDatabase()
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT RegistrationUploadFile_Id, RegistrationUploadFile_Name FROM tbl_RegistrationUploadFileLOV", con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<Registration> regfilestypeslist = new List<Registration>();
                        while (dr.Read())
                        {
                            regfilestypeslist.Add(new Registration
                            {
                                RegistrationUploadFile_Id = Convert.ToInt32(dr["RegistrationUploadFile_Id"]),
                                RegistrationUploadFile_Name = dr["RegistrationUploadFile_Name"].ToString()
                            });
                        }
                        return regfilestypeslist;
                    }
                }
            }
        }




        public List<Registration> GetAttachmentsByRegistrationId(string RegNumber)
        {
            List<Registration> attachments = new List<Registration>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM tbl_UploadRegistrationFiles WHERE RegNumber = @RegNumber";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@RegNumber", RegNumber);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Registration attachment = new Registration
                            {
                                UploadFileId = Convert.ToInt32(reader["UploadFileId"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                FileName = reader["FileName"].ToString(),
                                FileType = Convert.ToInt32(reader["FileType"]),

                            };

                            attachments.Add(attachment);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }

            return attachments;
        }

        public Registration GetRegistrationAttachmentById(int fileId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM tbl_UploadRegistrationFiles WHERE UploadFileId = @FileId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Registration
                            {
                                UploadFileId = Convert.ToInt32(reader["UploadFileId"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                FileName = reader["FileName"].ToString(),
                                FileType = Convert.ToInt32(reader["FileType"]),
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }

            return null;
        }


        public void UpdateRegistrationFile(int fileId, string newFileName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tbl_UploadFiles SET FileName = @NewFileName WHERE UploadFileId = @FileId", con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.Parameters.AddWithValue("@NewFileName", newFileName);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }
        }

        public void UpdateRegistrationFileDetails(int fileId, string newFileName, int fileType)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tbl_UploadRegistrationFiles SET FileName = @NewFileName, FileType = @FileType, UpdatedAt = GETDATE() WHERE UploadFileId = @FileId", con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.Parameters.AddWithValue("@NewFileName", newFileName);
                    cmd.Parameters.AddWithValue("@FileType", fileType);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle the exception 
                }
            }
        }


        public Registration GetRegistrationFileDetailsById(int fileId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM tbl_UploadRegistrationFiles WHERE UploadFileId = @FileId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FileId", fileId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Registration
                            {
                                UploadFileId = Convert.ToInt32(reader["UploadFileId"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                FileName = reader["FileName"].ToString(),
                                FileType = Convert.ToInt32(reader["FileType"]),

                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception (log, throw, etc.)
                }
            }

            return null;
        }






        //_______________________+++++++++++++++++++++++++++++Registration METHODS++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


        //_______________________+++++++++++++++++++++++++++++User METHODS++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        public int GetUserId()
        {
            int result;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetUserId", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    
                    result = (int)cmd.ExecuteScalar();
                }
            }

            return result;
        }







        public int UploadUserDataToDb(string userFname, string userLname, string userPhone, string userGender, string userAddress,
            string userEmail, int roleId, string picture, string createdBy)
        
        {
            log.LogCreation("Entering Method UploadUserDataToDb", "Info");
            int result = 0;

            try
            {
                
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("AddUser", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        //parameters
                        
                        command.Parameters.AddWithValue("@User_Fname", userFname);
                        command.Parameters.AddWithValue("@User_Lname", userLname);
                        command.Parameters.AddWithValue("@User_Phone", userPhone);
                        command.Parameters.AddWithValue("@User_Gender", userGender);
                        command.Parameters.AddWithValue("@User_Address", userAddress);
                        command.Parameters.AddWithValue("@User_Email", userEmail);
                        command.Parameters.AddWithValue("@Role_Id", roleId);
                        command.Parameters.AddWithValue("@Picture", picture);
                        command.Parameters.AddWithValue("@CreatedBy", createdBy);
                        command.Parameters.AddWithValue("@CreatedOn", SqlDbType.DateTime).Value = DateTime.Now;
                        command.Parameters.AddWithValue("@User_Status", 1);

                      

                   
                        result = command.ExecuteNonQuery();

                       
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception (Replace with your logging mechanism)
                Console.WriteLine($"Error uploading user data: {ex.Message}");
            }

            return result;
        }


        public int UpdateUserDataWithPicture(int userId, string userFname, string userLname, string userPhone, string userGender,
        string userAddress, string userEmail, int roleId, string picture, string updatedBy)
        {
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("UpdateUserDataWithPicture", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Parameters
                        command.Parameters.AddWithValue("@User_Id", userId);
                        command.Parameters.AddWithValue("@User_Fname", userFname);
                        command.Parameters.AddWithValue("@User_Lname", userLname);
                        command.Parameters.AddWithValue("@User_Phone", userPhone);
                        command.Parameters.AddWithValue("@User_Gender", userGender);
                        command.Parameters.AddWithValue("@User_Address", userAddress);
                        command.Parameters.AddWithValue("@User_Email", userEmail);
                        command.Parameters.AddWithValue("@Role_Id", roleId);
                        command.Parameters.AddWithValue("@Picture", picture);
                        command.Parameters.AddWithValue("@UpdatedBy", updatedBy);

                        // Execute the stored procedure
                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                Console.WriteLine($"Error updating user data with picture: {ex.Message}");
            }

            return result;
        }


        public List<Users> GetAllUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("GetAllUsersList", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            List<Users> users = new List<Users>();
                            while (dr.Read())
                            {
                                users.Add(new Users
                                {
                                    User_Id = Convert.ToInt32(dr["User_Id"]),
                                    User_Fname = dr["Full_Name"].ToString(),
                                    User_Phone = dr["User_Phone"].ToString(),
                                    User_Gender = dr["User_Gender"].ToString(),
                                    User_Address = dr["User_Address"].ToString(),
                                    User_Email = dr["User_Email"].ToString(),
                                    Role_Id = Convert.ToInt32(dr["Role_Id"]),
                                    Role_Name = dr["Role_Name"].ToString()
                                });
                            }
                            return users;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                throw new Exception("Error retrieving users: " + ex.Message, ex);
            }
        }


        public Users GetUserById(int userId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("GetUserById", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Users user = new Users
                                {
                                    User_Id = Convert.ToInt32(dr["User_Id"]),
                                    User_Fname = dr["User_Fname"].ToString(),
                                    User_Lname = dr["User_Lname"].ToString(),
                                    User_Phone = dr["User_Phone"].ToString(),
                                    User_Gender = dr["User_Gender"].ToString(),
                                    User_Address = dr["User_Address"].ToString(),
                                    User_Email = dr["User_Email"].ToString(),
                                    Role_Id = Convert.ToInt32(dr["Role_Id"]),
                                    Picture = dr["Picture"].ToString()
                                };

                                return user;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                throw new Exception("Error retrieving user by ID: " + ex.Message, ex);
            }

            return null; // Return null if user not found
        }


        //Deactive users
        public int DeactivateUserStatus(int userId)
        {
            log.LogCreation("Entering Method DeactivateUserStatus", "Info");
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("DeactivateUser", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Parameters
                        command.Parameters.AddWithValue("@User_Id", userId);

                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception (Replace with your logging mechanism)
                Console.WriteLine($"Error deactivating user status: {ex.Message}");
            }

            return result;
        }




        //_______________________+++++++++++++++++++++++++++++User METHODS++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


        //_______________________+++++++++++++++++++++++++++++Roles METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        public List<Role> GetRolesList()
        {
            using (var con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SelectRoles", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<Role> roles_list = new List<Role>();
                        while (dr.Read())
                        {
                            roles_list.Add(new Role
                            {
                                Role_Id = Convert.ToInt32(dr["Role_Id"]),
                                Role_Name = dr["Role_Name"].ToString()
                            });
                        }
                        return roles_list;
                    }
                }
            }
        }




        //_______________________+++++++++++++++++++++++++++++Roles METHODS+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //_______________________+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



        //*****************************************************PRINT METHODS****************************************************************
        //**********************************************************************************************************************************

        //*****************************************************REPORT METHODS****************************************************************
        //**********************************************************************************************************************************




        public List<Report> GetTotalSurchargeByRegNumber(bool applyFilter)
        {
            List<Report> reportEntries = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetTotalSurchargeByRegNumber", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add the parameter for applying the filter
                    cmd.Parameters.AddWithValue("@ApplyFilter", applyFilter);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Report entry = new Report
                            {
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                TotalSurcharge = Convert.ToInt32(reader["TotalSurcharge"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                Status = reader["Status"].ToString(),
                                CustomerName = reader["CustomerName"].ToString()
                            };

                            reportEntries.Add(entry);
                        }
                    }
                }
            }

            return reportEntries;
        }




        //registration

        public List<Report> GetRegistrationReport(DateTime? startDate, DateTime? endDate, bool activeFilter)
        {
            List<Report> reportEntries = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("Sp_Registration_report", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Check if Active is 1 and apply filter if activeFilter is true
                            if ((!activeFilter || Convert.ToBoolean(reader["Active"])) &&
                                (startDate == null || Convert.ToDateTime(reader["Reg_date"]) >= startDate) &&
                                (endDate == null || Convert.ToDateTime(reader["Reg_date"]) <= endDate))
                            {
                                Report entry = new Report
                                {
                                    Reg_Id = Convert.ToInt32(reader["Reg_Id"]),
                                    RegNumber = reader["RegNumber"].ToString(),
                                    AppNumber = reader["AppNumber"].ToString(),
                                    Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                    Inventory_Id = Convert.ToInt32(reader["Inventory_Id"]),
                                    Name = reader["Name"].ToString(),
                                    Description = reader["Description"].ToString(),
                                    Reg_date = Convert.ToDateTime(reader["Reg_date"]).ToString("yyyy-MM-dd"),
                                    Active = Convert.ToInt32(reader["Active"]),
                                    Status = reader["Status"].ToString(),
                                    Reg_Status = reader["Reg_Status"].ToString()
                                };

                                reportEntries.Add(entry);
                            }
                        }
                    }
                }
            }

            return reportEntries;
        }


        //Wave Off
        public List<Report> GetTotalWaveOffAmount()
        {
            List<Report> reportEntries = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("Sp_GetTotalWaveOffAmount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                   
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Report entry = new Report
                            {
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                TotalWaveOff = Convert.ToInt32(reader["TotalWaveOff"]),
                                RegNumber = reader["RegNumber"].ToString(),
                                Status = reader["Status"].ToString(),
                                CustomerName = reader["CustomerName"].ToString()
                            };

                            reportEntries.Add(entry);
                        }
                    }
                }
            }

            return reportEntries;
        }

        public List<Report> GetDetailedWaveOff(DateTime? startDate, DateTime? endDate)
        {
            List<Report> waveOffList = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("Sp_DetailedWaveOff", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (
                                (startDate == null || Convert.ToDateTime(reader["WavedOffDate"]) >= startDate) &&
                                (endDate == null || Convert.ToDateTime(reader["WavedOffDate"]) <= endDate))
                            {
                                Report waveoff = new Report
                                {
                                    RegNumber = reader["RegNumber"].ToString(),
                                    Surcharge = Convert.ToInt32(reader["Surcharge"]),
                                    Status = reader["Status"].ToString(),
                                    Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                    CustomerName = reader["CustomerName"].ToString(),
                                    AddedBy = reader["AddedBy"].ToString(),
                                    WavedOffDate = Convert.ToDateTime(reader["WavedOffDate"])
                                };

                                waveOffList.Add(waveoff);
                            }
                        }
                    }
                }
            }

            return waveOffList;
        }

        //Paid Surcharge
        public List<Report> GetPaidSurcharge()
        {
            List<Report> paidSurchargeList = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_GetPaidSurchargeAmount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                          
                                Report paidsurcharge = new Report
                                {
                                    RegNumber = reader["RegNumber"].ToString(),
                                    TotalSurchargePaid = Convert.ToInt32(reader["TotalSurchargePaid"]),
                                    Status = reader["Status"].ToString(),
                                    Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                    CustomerName = reader["CustomerName"].ToString()
                                };

                            paidSurchargeList.Add(paidsurcharge);
                            
                        }
                    }
                }
            }

            return paidSurchargeList;
        }


        public List<Report> GetDetailedPaidSurcharge(DateTime? startDate, DateTime? endDate)
        {
            List<Report> waveOffList = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("Sp_DetailedPaidSurcharge", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (
                                (startDate == null || Convert.ToDateTime(reader["PaymentDate"]) >= startDate) &&
                                (endDate == null || Convert.ToDateTime(reader["PaymentDate"]) <= endDate))
                            {
                                Report waveoff = new Report
                                {
                                    RegNumber = reader["RegNumber"].ToString(),
                                    Surcharge = Convert.ToInt32(reader["Surcharge"]),
                                    Status = reader["Status"].ToString(),
                                    Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                    CustomerName = reader["CustomerName"].ToString(),
                                    AddedBy = reader["AddedBy"].ToString(),
                                    PaymentDate = Convert.ToDateTime(reader["PaymentDate"])
                                };

                                waveOffList.Add(waveoff);
                            }
                        }
                    }
                }
            }

            return waveOffList;
        }





        public List<Report> GetRegistrationDetailsByIdforWelcomeReport(string Id)
        {
            List<Report> reportEntries = new List<Report>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRegistrationDetailsByIdforWelcomeReport", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RegNumber", Id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            
                                Report entry = new Report
                                {
                                    Reg_Id = Convert.ToInt32(reader["Reg_Id"]),
                                    RegNumber = reader["RegNumber"].ToString(),
                                    Project_Name = reader["Project_Name"].ToString(),
                                    CategoryName = reader["CategoryName"].ToString(),
                                    TypeName = reader["TypeName"].ToString(),
                                    inventoryName = reader["inventoryName"].ToString(),
                                    number = reader["number"].ToString(),
                                    sector = reader["sector"].ToString(),
                                    Block = reader["Block"].ToString(),
                                    Phase = reader["Phase"].ToString(),
                                    PlotCategory = reader["PlotCategory"].ToString(),
                                    Inventory_Id = Convert.ToInt32(reader["Inventory_Id"]),
                                    Name = reader["Name"].ToString(),
                                    Description = reader["Description"].ToString(),
                                    Reg_date = Convert.ToDateTime(reader["Reg_date"]).ToString("yyyy-MM-dd"),
                                    Cust_CNIC = reader["Cust_CNIC"].ToString(),
                                    Cust_Phone = reader["Cust_Phone"].ToString(),
                                    Cust_Email = reader["Cust_Email"].ToString(),
                                    Cust_Address = reader["Cust_Address"].ToString(),
                                    size_sqft = reader["size_sqft"].ToString()
                                };

                                reportEntries.Add(entry);
                            
                        }
                    }
                }
            }

            return reportEntries;
        }







        //*****************************************************REPORT METHODS****************************************************************
        //**********************************************************************************************************************************

        public void printreport(List<PaymentHistory> printpayment)
        {
            var report = new LocalReport();
            report.DataSources.Add(new ReportDataSource("PaymentDataSet", printpayment));
            report.ReportPath = "C:\\Property Management System\\Property Management System\\Reports\\PaymentHistoryReport.rdlc";

            PrintToPrinter(report);
        }

        public void PrintToPrinter(LocalReport report)
        {
            Export(report);
        }



        public static void Export(LocalReport report, bool print = true)
        {
            string deviceInfo =
             @"<DeviceInfo>
                <OutputFormat>EMF</OutputFormat>
                <PageWidth>8in</PageWidth>
                <PageHeight>11in</PageHeight>
                <MarginTop>0in</MarginTop>
                <MarginLeft>0.1in</MarginLeft>
                <MarginRight>0.1in</MarginRight>
                <MarginBottom>0in</MarginBottom>
            </DeviceInfo>";
            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("Image", deviceInfo, CreateStream, out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print();
            }
        }


        public static void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }

        public static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }

        public static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public static void DisposePrint()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }




        //*****************************************************PRINT METHODS****************************************************************
        //**********************************************************************************************************************************






        //*****************************************************INDEX/DASHBOARD METHODS******************************************************
        //**********************************************************************************************************************************



        public int GetInventoryCount()
        {
            int inventoryCount = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CountInventory", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Execute the scalar query to get the count
                    inventoryCount = (int)cmd.ExecuteScalar();
                }
            }

            return inventoryCount;
        }

        public int GetInventoryCountByProject(int projectid)
        {
            int inventoryCount = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CountInventoryByProject", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", projectid);

                    // Execute the scalar query to get the count
                    inventoryCount = (int)cmd.ExecuteScalar();
                }
            }

            return inventoryCount;
        }


        public int GetTotalCustomerCount()
        {
            int totalCustomers = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetTotalCustomerCount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalCustomers = Convert.ToInt32(reader["TotalCustomers"]);
                        }
                    }
                }
            }

            return totalCustomers;
        }




        public int GetRegistrationCount()
        {
            int registrationCount = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRegistrationCount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            registrationCount = Convert.ToInt32(reader["RegistrationCount"]);
                        }
                    }
                }
            }

            return registrationCount;
        }


        
        public int GetRegistrationCountByProject(int projectId)
        {
            int registrationCount = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRegistrationCountByProject", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            registrationCount = Convert.ToInt32(reader["RegistrationCount"]);
                        }
                    }
                }
            }

            return registrationCount;
        }



        public int GetUsersCount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetUsersCount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    count = (int)cmd.ExecuteScalar();
                }
            }

            return count;
        }


        public int GetTransferedRegistrationCount()
        {
            int transferedCount = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetTransferedRegistrationCount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    transferedCount = (int)cmd.ExecuteScalar();
                }
            }

            return transferedCount;
        }

        public int GetRefundRegistrationCount()
        {
            int refundCount = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetRefundRegistrationCount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    refundCount = (int)cmd.ExecuteScalar();
                }
            }

            return refundCount;
        }

        //get total payments by project
        public int TotalPaidAmountByProject(int projectid)
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_TotalPaidAmountByProject", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", projectid);


                    count = (int)cmd.ExecuteScalar();
                }
            }

            return count;
        }

        
        public int TotalPaidAmount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_TotalPaidAmount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    count = (int)cmd.ExecuteScalar();
                }
            }

            return count;
        }


          // get total due amount
        public int TotalDueAmount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_TotalDueAmount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    count = (int)cmd.ExecuteScalar();
                }
            }

            return count;
        }

        
          // get total due amount
        public int TotalDueAmountByProject(int projectid)
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_TotalDueAmountByProject", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", projectid);

                    count = (int)cmd.ExecuteScalar();
                }
            }

            return count;
        }



        public Tuple<int, int, int> DetailedTotalPaidAmount()
        {
            Tuple<int, int, int> amounts = null;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_GetDetailedTotalPaidAmount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int paidAmount = reader.GetInt32(reader.GetOrdinal("PaidAmount"));
                            int refundFee = reader.GetInt32(reader.GetOrdinal("RefundFee"));
                            int transferFee = reader.GetInt32(reader.GetOrdinal("TransferFee"));

                            amounts = new Tuple<int, int, int>(paidAmount, refundFee, transferFee);
                        }
                    }
                }
            }

            return amounts;
        }



        
        //open pop up to show detailed payments by projects
        public Tuple<int, int, int> DetailedTotalPaidAmountByProject(int? projectId)
        {
            Tuple<int, int, int> amounts = null;

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_GetDetailedTotalPaidAmountByProject", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int paidAmount = reader.GetInt32(reader.GetOrdinal("PaidAmount"));
                            int refundFee = reader.GetInt32(reader.GetOrdinal("RefundFee"));
                            int transferFee = reader.GetInt32(reader.GetOrdinal("TransferFee"));

                            amounts = new Tuple<int, int, int>(paidAmount, refundFee, transferFee);
                        }
                    }
                }
            }

            return amounts;
        }







        //*****************************************************INDEX/DASHBOARD METHODS******************************************************
        //**********************************************************************************************************************************







        public string Encode(string encryptString)
        {
            string EncryptionKey = "KbPeShVkYp3s6v9y$B&E)H@McQfTjWnZq4t7w!z%C*F-JaNdRgUkXp2s5u8x/A?D";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encryptString;
        }

        public string Decode(string cipherText)
        {
            string EncryptionKey = "KbPeShVkYp3s6v9y$B&E)H@McQfTjWnZq4t7w!z%C*F-JaNdRgUkXp2s5u8x/A?D";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }


        public List<PhaseModel> GetPhaseByID(int PhaseId)
        {
            List<PhaseModel> lst = new List<PhaseModel>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand com = new SqlCommand("SP_GetPhaseByID", con);
                com.Parameters.AddWithValue("@PhaseID", PhaseId);
                com.CommandType = CommandType.StoredProcedure;
                SqlDataReader rdr = com.ExecuteReader();
                while (rdr.Read())
                {
                    lst.Add(new PhaseModel
                    {
                        PhaseId = Convert.ToInt32(rdr["Phase_Id"].ToString()),
                        PhaseName = Decode(rdr["PhaseName"].ToString()),
                        PhaseDescription = Decode(rdr["PhaseDescription"].ToString()),
                        ProjectId = rdr["Project_Id"].ToString(),
                        ProjectName = Decode(rdr["Project_Name"].ToString()),
                    });
                }
                return lst;
            }
        }



    }
}