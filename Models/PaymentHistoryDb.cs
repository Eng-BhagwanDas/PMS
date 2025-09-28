using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Security.Claims;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System.Security.Cryptography;
using Antlr.Runtime.Tree;
using System.Web.DynamicData;
using Property_Management_System.Models.DatabaseAccessLayer;

namespace Property_Management_System.Models
{
    public class PaymentHistoryDb
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;
        Logger log = new Logger();




        //List of All Payments
        public List<PaymentHistory> GetPaymentHistoryListFromDatabase(int projectId)
        {
            List<PaymentHistory> paymentHistoryList = new List<PaymentHistory>();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetPaymentsByRegistration", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        PaymentHistory payment = new PaymentHistory
                        {
                            RegNumber = dr["RegNumber"].ToString(),
                            PaymentId = Convert.ToInt32(dr["PaymentId"]),
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            Name = dr["Name"].ToString(),
                            TotalAmount = Convert.ToInt32(dr["TotalAmount"]),
                            LatestPaymentDate = Convert.ToDateTime(dr["LatestPaymentDate"]),
                            DisplayPaymentDate = Convert.ToDateTime(dr["LatestPaymentDate"]).ToString("dd MMM yyyy")
                        };

                        paymentHistoryList.Add(payment);
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return paymentHistoryList;
        }

        //payments details

        public List<PaymentHistory> GetPaymentsByRegistrationNumber(string regNumber)
        {
            List<PaymentHistory> paymentDetails = new List<PaymentHistory>();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetPaidPaymentsForSpecificRegistrationNumber", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        PaymentHistory payment = new PaymentHistory
                        {
                            //PaymentId = Convert.ToInt32(dr["PaymentId"]),
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            Name = dr["Name"].ToString(),
                            RegNumber = dr["RegNumber"].ToString(),
                            PaymentType_Id = Convert.ToInt32(dr["PaymentType_Id"]),
                            PaymentType_Name = dr["PaymentType_Name"].ToString(),
                            Amount = Convert.ToInt32(dr["Amount"]),
                            PaymentDate = Convert.ToDateTime(dr["PaymentDate"]),
                            DisplayPaymentDate = Convert.ToDateTime(dr["PaymentDate"]).ToString("dd MMM yyyy")
                        };

                        paymentDetails.Add(payment);
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return paymentDetails;
        }

        //
        public int SubmitNewPayment(PaymentHistory paymentHistory)
        {
            int result = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand paymentCommand = new SqlCommand("AddPaymentHistory", con);
                    paymentCommand.CommandType = CommandType.StoredProcedure;

                    paymentCommand.Parameters.AddWithValue("@Cust_ID", paymentHistory.Cust_ID);
                    paymentCommand.Parameters.AddWithValue("@RegNumber", paymentHistory.RegNumber);
                    paymentCommand.Parameters.AddWithValue("@PaymentType_Id", paymentHistory.PaymentType_Id);
                    paymentCommand.Parameters.AddWithValue("@Amount", paymentHistory.Amount);
                    paymentCommand.Parameters.AddWithValue("@PaymentDate", DBNull.Value);
                    paymentCommand.Parameters.AddWithValue("@Project_Id", paymentHistory.Project_Id);
                    paymentCommand.Parameters.AddWithValue("@CreatedBy", paymentHistory.CreatedBy);
                    paymentCommand.Parameters.AddWithValue("@DueDate", paymentHistory.DueDate);
                    paymentCommand.Parameters.AddWithValue("@Status", "UnPaid");
                    paymentCommand.Parameters.AddWithValue("@ExtraAmountReason", paymentHistory.ExtraAmountReason);
                    paymentCommand.Parameters.AddWithValue("@Surcharge", 0);
                    
                    result = paymentCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return result;
        }



        public PaymentHistory ReteriveInformationForRegNumber(string regNumber)
        {
            PaymentHistory infoRegNumberPayment = null;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ReteriveInformationForRegNumber", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        infoRegNumberPayment = new PaymentHistory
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

            return infoRegNumberPayment;
        }



        //payments details for Specific registration

        public List<PaymentHistory> GetPaymentsForSpecificRegistrationNumber(string regNumber)
        {
            List<PaymentHistory> paymentDetails = new List<PaymentHistory>();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetPaymentsForSpecificRegistrationNumber", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        PaymentHistory payment = new PaymentHistory
                        {
                            //PaymentId = Convert.ToInt32(dr["PaymentId"]),
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            RegNumber = dr["RegNumber"].ToString(),
                            Name = dr["Name"].ToString(),
                            PaymentType_Id = Convert.ToInt32(dr["PaymentType_Id"]),
                            DisplayPaymentType = dr["DisplayPaymentType"].ToString(),
                            Amount = Convert.ToInt32(dr["Amount"]),
                            DueDate = Convert.ToDateTime(dr["DueDate"]),
                            DisplayDueDate = Convert.ToDateTime(dr["DueDate"]).ToString("dd MMM yyyy"),
                            Status = dr["status"].ToString(),
                        };

                        paymentDetails.Add(payment);
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return paymentDetails;
        }

        //payments details for Specific registration print report

        public List<PaymentHistory> GetPaymentsForSpecificRegistrationNumberReport(string regNumber)
        {
            List<PaymentHistory> paymentDetails = new List<PaymentHistory>();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetPaymentsForSpecificRegistrationNumberReport", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        PaymentHistory payment = new PaymentHistory
                        {
                            //PaymentId = Convert.ToInt32(dr["PaymentId"]),
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            RegNumber = dr["RegNumber"].ToString(),
                            Name = dr["Name"].ToString(),
                            PaymentType_Id = Convert.ToInt32(dr["PaymentType_Id"]),
                            DisplayPaymentType = dr["DisplayPaymentType"].ToString(),
                            Amount = Convert.ToInt32(dr["Amount"]),
                            DueDate = Convert.ToDateTime(dr["DueDate"]),
                            DisplayDueDate = Convert.ToDateTime(dr["DueDate"]).ToString("dd MMM yyyy"),
                            DisplayPaymentDate = dr["PaymentDate"] != DBNull.Value
                                ? Convert.ToDateTime(dr["PaymentDate"]).ToString("dd MMM yyyy")
                                : "----",
                            Status = dr["status"].ToString(),
                            number = dr["number"].ToString(), 
                            phase = dr["phase"].ToString(), 
                            block = dr["block"].ToString(), 
                            sector = dr["sector"].ToString(), 
                            CategoryName = dr["CategoryName"].ToString(),
                            TypeName = dr["TypeName"].ToString(),
                            PlotCategory = dr["PlotCategory"].ToString(),
                            Project_Name = dr["Project_Name"].ToString(),
                            Cust_Address = dr["Cust_Address"].ToString(),
                            Cust_Phone = dr["Cust_Phone"].ToString(),
                            Cust_CNIC = dr["Cust_CNIC"].ToString(),

                        };

                        paymentDetails.Add(payment);
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return paymentDetails;
        }


        //Add payment for specific Month


        public int AddPaymentToPaymentHistory(PaymentHistory paymentHistory, string username)
        {
            int rowsAffected = 0;
            try
            {
                string email = GetCustomerEmail(paymentHistory.Cust_ID);
                DBAccess db = new DBAccess();

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand command = new SqlCommand("AddPaymentToPaymentHistory", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Cust_ID", paymentHistory.Cust_ID);
                        command.Parameters.AddWithValue("@RegNumber", paymentHistory.RegNumber);
                        // command.Parameters.AddWithValue("@PaymentType_Id", paymentHistory.PaymentType_Id);
                        command.Parameters.AddWithValue("@PaymentDate", paymentHistory.PaymentDate);
                        command.Parameters.AddWithValue("@PaidAmount", paymentHistory.PaidAmount);
                        command.Parameters.AddWithValue("@PaidBy", username);
                        command.Parameters.AddWithValue("@DueDate", paymentHistory.DueDate);
                        command.Parameters.AddWithValue("@Status", "Paid");

                        
                        rowsAffected = command.ExecuteNonQuery();




                        
                        return rowsAffected;
                    }

                    
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                // Return a specific value indicating failure if needed
                return 0;
            }
        }

        //print paid receipt
        public List<PaymentHistory> GetPaymentDetailsByDueDateAndRegnumberForPrint(PaymentHistory paymentHistory)
        {
            log.LogCreation("Entering Method GetPaymentDetailsByDueDateAndRegnumberForPrint", "Info");
            List<PaymentHistory> printPayment = new List<PaymentHistory>();
            SqlConnection connection = null;

            try
            {
                log.LogCreation("Entering try block Method GetPaymentDetailsByDueDateAndRegnumberForPrint", "Info");
                connection = new SqlConnection(cs);
                connection.Open();

                log.LogCreation("Sql Connection Succeed GetPaymentDetailsByDueDateAndRegnumberForPrint", "Info");

                using (SqlCommand cmd = new SqlCommand("GetPaymentDetailsByDueDateAndAmountForPrint", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DueDate", paymentHistory.DueDate);
                    cmd.Parameters.AddWithValue("@RegNumber", paymentHistory.RegNumber);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            log.LogCreation("Reading payment details from the database", "Info");
                            PaymentHistory payment = new PaymentHistory
                            {
                                Name = reader["Name"].ToString(),
                                RegNumber = reader["RegNumber"].ToString(),
                                PaymentType_Name = reader["PaymentType_Name"].ToString(),
                                Amount = Convert.ToInt32(reader["Amount"]),
                                PaymentDate = ((DateTime)reader["PaymentDate"]).Date,
                                Project_Name = reader["Project_Name"].ToString(),
                                DueDate = Convert.ToDateTime(reader["DueDate"]).Date,
                                InventoryDetails = reader["InventoryDetails"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                                Cust_CNIC = reader["Cust_CNIC"].ToString(),
                                Cust_Phone = reader["Cust_Phone"].ToString(),
                                Cust_Email = reader["Cust_Email"].ToString(),
                                Cust_Address = reader["Cust_Address"].ToString(),
                                Status = reader["Status"].ToString(),
                                Surcharge = Convert.ToInt32(reader["Surcharge"])

                            };
                            log.LogCreation("print list", "Info");
                            printPayment.Add(payment);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.LogCreation($"An error occurred: {ex.Message}", "Error");
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return printPayment;
        }

        
        //print payment challan
        public List<PaymentHistory> GetPaymentDetailsByDueDateAndRegnumberForPrintChallan(PaymentHistory paymentHistory)
        {
            log.LogCreation("Entering Method GetPaymentDetailsByDueDateAndRegnumberForPrintChallan", "Info");
            List<PaymentHistory> printPayment = new List<PaymentHistory>();
            SqlConnection connection = null;

            try
            {
                log.LogCreation("Entering try block Method GetPaymentDetailsByDueDateAndRegnumberForPrintChallan", "Info");
                connection = new SqlConnection(cs);
                connection.Open();

                log.LogCreation("Sql Connection Succeed GetPaymentDetailsByDueDateAndRegnumberForPrintChallan", "Info");

                using (SqlCommand cmd = new SqlCommand("GetPaymentDetailsByDueDateAndAmountForPrint", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DueDate", paymentHistory.DueDate);
                    cmd.Parameters.AddWithValue("@RegNumber", paymentHistory.RegNumber);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            log.LogCreation("Reading payment details from the database", "Info");
                            PaymentHistory payment = new PaymentHistory
                            {
                                Name = reader["Name"].ToString(),
                                RegNumber = reader["RegNumber"].ToString(),
                                PaymentType_Name = reader["PaymentType_Name"].ToString(),
                                Amount = Convert.ToInt32(reader["Amount"]),
                                AmountInWords = ConvertAmountToWords(Convert.ToInt32(reader["Amount"])).ToUpper(),
                                Project_Name = reader["Project_Name"].ToString(),
                                DueDate = Convert.ToDateTime(reader["DueDate"]).Date,
                                DisplayDueDate = Convert.ToDateTime(reader["DueDate"]).ToString("dd MMM yyyy"),
                                InventoryDetails = reader["InventoryDetails"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                                Cust_CNIC = reader["Cust_CNIC"].ToString(),
                                Cust_Phone = reader["Cust_Phone"].ToString(),
                                Cust_Email = reader["Cust_Email"].ToString(),
                                Cust_Address = reader["Cust_Address"].ToString(),
                                Status = reader["Status"].ToString(),
                                ChallanNo = (reader["ChallanNo"] as int?) ?? 0

                            };
                            log.LogCreation("print list", "Info");
                            printPayment.Add(payment);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.LogCreation($"An error occurred: {ex.Message}", "Error");
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return printPayment;
        }



        //convert amount into words
        private string ConvertAmountToWords(int amount)
        {
            if (amount == 0)
            {
                return "Zero";
            }

            string[] units = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            string[] teens = { "", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
            string[] tens = { "", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
            string[] thousands = { "", "Thousand", "Million", "Billion", "Trillion" };

            int groupIndex = 0;
            string result = "";

            while (amount > 0)
            {
                int chunk = amount % 1000;
                if (chunk != 0)
                {
                    string chunkResult = "";

                    if (chunk >= 100)
                    {
                        chunkResult += units[chunk / 100] + " Hundred";
                        chunk %= 100;

                        if (chunk > 0)
                        {
                            chunkResult += " and ";
                        }
                    }

                    if (chunk >= 20)
                    {
                        chunkResult += tens[chunk / 10];
                        chunk %= 10;

                        if (chunk > 0)
                        {
                            chunkResult += " ";
                        }
                    }

                    if (chunk > 0 && chunk < 10)
                    {
                        chunkResult += units[chunk];
                    }
                    else if (chunk >= 11 && chunk <= 19)
                    {
                        chunkResult += teens[chunk - 10];
                    }

                    if (!string.IsNullOrEmpty(chunkResult))
                    {
                        result = chunkResult + " " + thousands[groupIndex] + " " + result;
                    }
                }

                groupIndex++;
                amount /= 1000;
            }

            return result.Trim();
        }


        public List<PaymentHistory> GetPaymentDetailsRegnumberForPrint(string regNumber)
        {
            log.LogCreation("Entering Method GetPaymentDetailsRegnumberForPrint", "Info");
            List<PaymentHistory> printPayment = new List<PaymentHistory>();
            SqlConnection connection = null;

            try
            {
                log.LogCreation("Entering try block Method GetPaymentDetailsRegnumberForPrint", "Info");
                connection = new SqlConnection(cs);
                connection.Open();

                log.LogCreation("Sql Connection Succeed GetPaymentDetailsRegnumberForPrint", "Info");

                using (SqlCommand cmd = new SqlCommand("GetPaymentDetailsByRegNumberForPrint", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                   
                    cmd.Parameters.AddWithValue("@RegNumber", regNumber);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            log.LogCreation("Reading payment details from the database", "Info");
                            PaymentHistory payment = new PaymentHistory
                            {
                                Name = reader["Name"].ToString(),
                                RegNumber = reader["RegNumber"].ToString(),
                                PaymentType_Name = reader["PaymentType_Name"].ToString(),
                                Amount = Convert.ToInt32(reader["Amount"]),
                                PaymentDate = ((DateTime)reader["PaymentDate"]).Date,
                                Project_Name = reader["Project_Name"].ToString(),
                                DueDate = Convert.ToDateTime(reader["DueDate"]).Date,
                                InventoryDetails = reader["InventoryDetails"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                                Cust_CNIC = reader["Cust_CNIC"].ToString(),
                                Cust_Phone = reader["Cust_Phone"].ToString(),
                                Cust_Email = reader["Cust_Email"].ToString(),
                                Cust_Address = reader["Cust_Address"].ToString(),
                                Status = reader["Status"].ToString(),
                                Surcharge = Convert.ToInt32(reader["Surcharge"])

                            };
                            log.LogCreation("print list", "Info");
                            printPayment.Add(payment);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.LogCreation($"An error occurred: {ex.Message}", "Error");
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return printPayment;
        }



        //get surcharge paid for customer ***************************TODO***************************************
        public List<PaymentHistory> GetPaymentDetailsRegnumberForSurchargePrint(PaymentHistory paymentHistory)
        {
            List<PaymentHistory> printPayment = new List<PaymentHistory>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetPaymentDetailsByDueDateAndAmountForPrint", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RegNumber", paymentHistory.RegNumber);


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PaymentHistory payment = new PaymentHistory
                            {
                                Name = reader["Name"].ToString(),
                                RegNumber = reader["RegNumber"].ToString(),
                                PaymentType_Name = reader["PaymentType_Name"].ToString(),
                                Amount = Convert.ToInt32(reader["Amount"]),
                                PaymentDate = ((DateTime)reader["PaymentDate"]).Date,
                                Project_Name = reader["Project_Name"].ToString(),
                                DueDate = Convert.ToDateTime(reader["DueDate"]).Date,
                                InventoryDetails = reader["InventoryDetails"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                                Cust_CNIC = reader["Cust_CNIC"].ToString(),
                                Cust_Phone = reader["Cust_Phone"].ToString(),
                                Cust_Email = reader["Cust_Email"].ToString(),
                                Cust_Address = reader["Cust_Address"].ToString(),
                                Status = reader["Status"].ToString(),
                                Surcharge = Convert.ToInt32(reader["Surcharge"])
                            };

                            printPayment.Add(payment);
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

            return printPayment;
        }


        public string GetCustomerEmail(int CustID)
        {

            string email = string.Empty;
            DataTable dt = new DataTable();


            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand command = new SqlCommand("Select Cust_Email from tbl_Customer WHERE Cust_ID ="+CustID, con))
                {

                    SqlDataAdapter da = new SqlDataAdapter(command);
                    // this will query your database and return the result to your datatable
                    da.Fill(dt);

                    email = dt.Rows[0]["Cust_Email"].ToString();
                   
                }
                con.Close();
            }






            return email;
        }




        // Add payment history
        public void AddPayment(PaymentHistory paymentHistory)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand command = new SqlCommand("AddPayment", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Cust_ID", paymentHistory.Cust_ID);
                        command.Parameters.AddWithValue("@RegNumber", paymentHistory.RegNumber);
                        command.Parameters.AddWithValue("@PaymentType_Id", paymentHistory.PaymentType_Id);
                        command.Parameters.AddWithValue("@Amount", paymentHistory.Amount);
                        command.Parameters.AddWithValue("@PaymentDate", paymentHistory.PaymentDate);

                        command.ExecuteNonQuery();
                    }
                    con.Close();
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        // Get payment types for dropdownlist
        public List<PaymentType> GetPaymentTypesFromDatabase()
        {
            List<PaymentType> paymentTypes = new List<PaymentType>();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT PaymentType_Id, PaymentType_Name from tbl_PaymentType", con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        paymentTypes.Add(new PaymentType
                        {
                            PaymentType_Id = Convert.ToInt32(dr["PaymentType_Id"]),
                            PaymentType_Name = dr["PaymentType_Name"].ToString()
                        });
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return paymentTypes;
        }

        public PaymentHistory GetPaymentInfoByRegistrationByRegNum(string registrationnumber)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("GetPaymentInfoFromRegistrationtblByRegNum", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RegNumber", registrationnumber);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PaymentHistory paymentHistory = new PaymentHistory
                                {
                                    Reg_Id = Convert.ToInt32(reader["Reg_Id"]),
                                    AppNumber = reader["AppNumber"].ToString(),
                                    Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                    Name = reader["Name"].ToString(),
                                    Inventory_Id = Convert.ToInt32(reader["Inventory_Id"]),
                                    Inventorydetail = reader["Inventorydetail"].ToString()
                                };

                                return paymentHistory;
                            }
                        }
                    }
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return null;
        }
    }
}
