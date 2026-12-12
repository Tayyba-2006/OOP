
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Airplane_management_system.Booking
{
    public class BookingRepository
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=AirManagemetDB;Trusted_Connection=True;";

        public List<BookingModel> LoadBookings()
        {
            List<BookingModel> bookings = new List<BookingModel>();

            SqlConnection con = new SqlConnection(connectionString);

            string query = "SELECT FlightID FROM Bookings";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                BookingModel b = new BookingModel();

                b.FlightID = reader["FlightID"].ToString();

                bookings.Add(b);
            }

            con.Close();

            return bookings;
        }

        public bool AddBooking(string flightId)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "INSERT INTO Bookings (FlightID) VALUES (@id)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", flightId);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            con.Close();

            return rowsAffected > 0;
        }

        public bool DeleteBooking(string flightId)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "DELETE TOP (1) FROM Bookings WHERE FlightID = @id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", flightId);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            con.Close();

            return rowsAffected > 0;
        }
    }
}
