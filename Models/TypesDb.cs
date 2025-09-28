using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Property_Management_System.Models
{
    public class TypesDb
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;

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
                if (con != null && con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return types;
        }
    }
}
