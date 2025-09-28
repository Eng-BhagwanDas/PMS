using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class CategoriesDb
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;

        public List<Categories> ListAllCategories()
        {
            List<Categories> category = new List<Categories>();

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("GetCategories", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Categories categories = new Categories
                                {
                                    CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                    CategoryName = reader["CategoryName"].ToString(),
                                };

                                category.Add(categories);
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

            return category;
        }
    }
}
