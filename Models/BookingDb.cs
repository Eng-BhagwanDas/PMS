using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Property_Management_System.Models
{
    public class BookingDb
    {
        private string cs = ConfigurationManager.ConnectionStrings["PMSDB"].ConnectionString;

        public Booking GetBookingById(int bookingId)
        {
            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetBookingById", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Booking booking = new Booking
                            {
                                BookingId = Convert.ToInt32(reader["BookingId"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                AppNumber = reader["AppNumber"].ToString(),
                                Cust_ID = Convert.ToInt32(reader["Cust_ID"]),
                                Name = reader["Name"].ToString(),
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                TypeId = Convert.ToInt32(reader["TypeId"]),
                                Size = reader["Size"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                                Description = reader["Description"].ToString(),
                                BookingAmount =Convert.ToInt32(reader["BookingAmount"]),
                                BookingDate = Convert.ToDateTime(reader["BookingDate"])

                            };

                            return booking;
                        }
                    }
                }

                connection.Close();
            }

            return null;
        }

        public List<Booking> ListAllBookings()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("GetBookingInfo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Booking booking = new Booking
                            {
                                BookingId = Convert.ToInt32(reader["BookingId"]),
                                Project_Id = Convert.ToInt32(reader["Project_Id"]),
                                AppNumber = reader["AppNumber"].ToString(),
                                Name = reader["Name"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                TypeName = reader["TypeName"].ToString(),
                                Size = reader["Size"].ToString(),
                                Description = reader["Description"].ToString(),
                                BookingAmount = Convert.ToInt32(reader["BookingAmount"]),
                                BookingDate = Convert.ToDateTime(reader["BookingDate"]),
                                Status = Convert.ToBoolean(reader["Status"])
                            };

                            bookings.Add(booking);
                        }
                    }
                }

                connection.Close();
            }

            return bookings;
        }

        public void AddBooking(Booking booking)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Get the latest application number
                string latestAppNumber = GetLatestAppNumber();

                // Increment the application number for the new entry
                booking.AppNumber = IncrementAppNumber(latestAppNumber);

                using (SqlCommand command = new SqlCommand("AddBooking", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("Project_Id", booking.Project_Id);
                    command.Parameters.AddWithValue("@AppNumber", booking.AppNumber);
                    command.Parameters.AddWithValue("@Cust_ID", booking.Cust_ID);
                    command.Parameters.AddWithValue("@CategoryId", booking.CategoryId);
                    command.Parameters.AddWithValue("@TypeId", booking.TypeId);
                    command.Parameters.AddWithValue("@Size", booking.Size);
                    command.Parameters.AddWithValue("@Description", booking.Description);
                    command.Parameters.AddWithValue("@BookingAmount", booking.BookingAmount);
                    command.Parameters.AddWithValue("@BookingDate", booking.BookingDate);
                    command.Parameters.AddWithValue("@Status", 0);
                    command.Parameters.AddWithValue("@CreatedBy", booking.CreatedBy);
                    command.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                    command.Parameters.AddWithValue("@Active", 1);

                    command.ExecuteNonQuery();
                }

                con.Close();
            }
        }

        // Method to get the latest application number from the database
        public string GetLatestAppNumber()
        {
            using (SqlConnection connection = new SqlConnection(cs))
            {
                connection.Open();
                string latestAppNumber = "appnum00000"; // Default starting value

                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 AppNumber FROM tbl_Bookings ORDER BY BookingId DESC", connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            latestAppNumber = reader["AppNumber"].ToString();
                        }
                    }
                }

               

                return latestAppNumber;
            }
        }

        // Method to increment the application number
        public string IncrementAppNumber(string appNumber)
        {
            //subtracting the numeric part of string
            string numericPart = appNumber.Substring(6);

            // Increment the numeric part
            int newNumericValue = int.Parse(numericPart) + 1;

            // Format the new numeric value with leading zeros
            string newNumericPart = newNumericValue.ToString("D5");

            return "appnum" + newNumericPart;
        }

        //update booking status after successful registration
        public void UpdateBookingStatus(int bookingId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand command = new SqlCommand("UpdateBookingStatus", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BookingId", bookingId);

                    command.ExecuteNonQuery();
                }

                con.Close();
            }
        }


        // update booking

        public int UpdateBooking(Booking booking)
        {
            int i;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("UpdateBooking", con))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@BookingId", booking.BookingId);
                    command.Parameters.AddWithValue("@Project_Id", booking.Project_Id);
                    command.Parameters.AddWithValue("@AppNumber", booking.AppNumber);
                    command.Parameters.AddWithValue("@Cust_ID", booking.Cust_ID);
                    command.Parameters.AddWithValue("@CategoryId", booking.CategoryId);
                    command.Parameters.AddWithValue("@TypeId", booking.TypeId);
                    command.Parameters.AddWithValue("@Size", booking.Size);
                    command.Parameters.AddWithValue("@Description", booking.Description);
                    command.Parameters.AddWithValue("@BookingAmount", booking.BookingAmount);
                    command.Parameters.AddWithValue("@BookingDate", booking.BookingDate);
                    command.Parameters.AddWithValue("@ModifiedBy", booking.ModifiedBy);
                    command.Parameters.AddWithValue("@ModifiedON", DateTime.Now);
                    i = command.ExecuteNonQuery();
                }
            }
            return i;
        }

        public int DeActiveBooking(int bookingid)
        {
            int i;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("DeActiveBooking", con))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@BookingId", bookingid);
                    
                    i = command.ExecuteNonQuery();
                }
            }
            return i;
        }

    }
}
