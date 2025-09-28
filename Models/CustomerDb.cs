using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Web.Mvc;

namespace Property_Management_System.Models
{
    public class CustomerDb
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;

        public object Cust_DOB { get; private set; }

        public List<Customer> ListAllCustomers()
        {
            List<Customer> customers = new List<Customer>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetCustomerInfo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer
                            {
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                Name = reader["Name"].ToString(),
                                Cust_CNIC = reader["Cust_CNIC"].ToString(),
                                Cust_Email = reader["Cust_Email"].ToString(),
                                Cust_Address = reader["Cust_Address"].ToString()
                            };

                            customers.Add(customer);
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

            return customers;
        }

        public List<SelectListItem> ListAllCustomersForDropdown()
        {
            List<Customer> customers = ListAllCustomers();
            List<SelectListItem> customerList = new List<SelectListItem>();

            foreach (var customer in customers)
            {
                string displayText = $"{customer.Name} | {customer.Cust_CNIC}";
                customerList.Add(new SelectListItem { Value = customer.Cust_ID.ToString(), Text = displayText });
            }

            return customerList;
        }


        public int AddCustomer(Customer customer)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                {
                    connection.Open();

                    SqlCommand command = new SqlCommand("AddCustomer", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Cust_Fname", customer.Cust_Fname);
                    command.Parameters.AddWithValue("@Cust_Lname", customer.Cust_Lname);
                    command.Parameters.AddWithValue("@Cust_CNIC", customer.Cust_CNIC);
                    command.Parameters.AddWithValue("@Cust_Phone", customer.Cust_Phone);
                    command.Parameters.AddWithValue("@Cust_Email", customer.Cust_Email);
                    command.Parameters.AddWithValue("@Cust_Address", customer.Cust_Address);
                    command.Parameters.AddWithValue("@Cust_Gender", customer.Cust_Gender);
                    command.Parameters.AddWithValue("@Cust_DOB", customer.Cust_DOB);
                    command.Parameters.AddWithValue("@NK_Fname", customer.NK_Fname);
                    command.Parameters.AddWithValue("@NK_Lname", customer.NK_Lname);
                    command.Parameters.AddWithValue("@NK_Relation", customer.NK_Relation);
                    command.Parameters.AddWithValue("@NK_Phone", customer.NK_Phone);
                    command.Parameters.AddWithValue("@NK_Email", customer.NK_Email);
                    command.Parameters.AddWithValue("NK_CNIC", customer.NK_CNIC);
                    command.Parameters.AddWithValue("@NK_Address", customer.NK_Address);
                    command.Parameters.AddWithValue("@Status", 1);
                    command.Parameters.AddWithValue("@CreatedBy", customer.CreatedBy);
                    command.Parameters.AddWithValue("@CreatedOn", DateTime.Now);

                    // Add output parameter for Cust_ID
                    SqlParameter returnParam = command.Parameters.Add("@Cust_ID", SqlDbType.Int);
                    returnParam.Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    // Check if the output parameter is DBNull.Value
                    if (returnParam.Value != DBNull.Value)
                    {
                        // Retrieve the Cust_ID from the output parameter
                        int addedCustId = Convert.ToInt32(returnParam.Value);
                        return addedCustId;
                    }
                    else
                    {
                        // Handle the case where Cust_ID is DBNull.Value (perhaps log an error or throw an exception)
                        Console.WriteLine("Cust_ID is DBNull.Value");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return 0;
        }



        //GetcustomerById method for editing customers information

        public Customer GetcustomerById(int customerId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("GetCustomerDetailsWithProfilePic", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Cust_ID", customerId);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Customer
                        {
                            Cust_ID = Convert.ToInt32(dr["Cust_ID"]),
                            Cust_Fname = dr["Cust_Fname"].ToString(),
                            Cust_Lname = dr["Cust_Lname"].ToString(),
                            Cust_CNIC = dr["Cust_CNIC"].ToString(),
                            Cust_Phone = dr["Cust_Phone"].ToString(),
                            Cust_Email = dr["Cust_Email"].ToString(),
                            Cust_Address = dr["Cust_Address"].ToString(),
                            Cust_Gender = dr["Cust_Gender"].ToString(),
                            Cust_DOB = dr["Cust_DOB"] != DBNull.Value ? Convert.ToDateTime(dr["Cust_DOB"]) : (DateTime?)null,
                            NK_Fname = dr["NK_Fname"].ToString(),
                            NK_Lname = dr["NK_Lname"].ToString(),
                            NK_CNIC = dr["NK_CNIC"].ToString(),
                            NK_Phone = dr["NK_Phone"].ToString(),
                            NK_Email = dr["NK_Email"].ToString(),
                            NK_Relation = dr["NK_Relation"].ToString(),
                            NK_Address = dr["NK_Address"].ToString(),
                            FileName = dr["FileName"].ToString()
                        };
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }


        //update customers 
        public int UpdateCustomer(Customer customer)
        {
            int i;

            using (SqlConnection con1 = new SqlConnection(cs))
            {
                con1.Open();
                using (SqlCommand command1 = new SqlCommand("DeActiveCustomerStatus", con1))
                {
                    command1.CommandType = CommandType.StoredProcedure;


                    command1.Parameters.AddWithValue("@Cust_ID", customer.Cust_ID);
                    
                   

                    i = command1.ExecuteNonQuery();
                }
            }


            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("UpdateCustomer", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                   
                    command.Parameters.AddWithValue("@Cust_ID", customer.Cust_ID);
                    command.Parameters.AddWithValue("@Cust_Fname", customer.Cust_Fname);
                    command.Parameters.AddWithValue("@Cust_Lname", customer.Cust_Lname);
                    command.Parameters.AddWithValue("@Cust_CNIC", customer.Cust_CNIC);
                    command.Parameters.AddWithValue("@Cust_Phone", customer.Cust_Phone);
                    command.Parameters.AddWithValue("@Cust_Email", customer.Cust_Email);
                    command.Parameters.AddWithValue("@Cust_Address", customer.Cust_Address);
                    command.Parameters.AddWithValue("@Cust_Gender", customer.Cust_Gender);
                    command.Parameters.AddWithValue("@Cust_DOB", customer.Cust_DOB);
                    command.Parameters.AddWithValue("@NK_Fname", customer.NK_Fname);
                    command.Parameters.AddWithValue("@NK_Lname", customer.NK_Lname);
                    command.Parameters.AddWithValue("@NK_Relation", customer.NK_Relation);
                    command.Parameters.AddWithValue("@NK_Phone", customer.NK_Phone);
                    command.Parameters.AddWithValue("@NK_Email", customer.NK_Email);
                    command.Parameters.AddWithValue("NK_CNIC", customer.NK_CNIC);
                    command.Parameters.AddWithValue("@NK_Address", customer.NK_Address);
                    command.Parameters.AddWithValue("@Status", 1);
                    command.Parameters.AddWithValue("@CreatedBy", customer.CreatedBy);
                    command.Parameters.AddWithValue("@CreatedOn", DateTime.Now);

                    i = command.ExecuteNonQuery();
                }
            }
            return i;
        }





        //encode and decode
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

    }
}
