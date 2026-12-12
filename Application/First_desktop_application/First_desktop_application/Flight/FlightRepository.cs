
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Airplane_management_system.Flight
{
    public class FlightRepository
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=AirManagemetDB;Trusted_Connection=True;";

        public List<FlightModel> LoadData()
        {
            List<FlightModel> flights = new List<FlightModel>();

            SqlConnection con = new SqlConnection(connectionString);

            string query = "SELECT * FROM Flights ORDER BY FlightID";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                FlightModel f = new FlightModel();

                f.FlightID = reader["FlightID"].ToString();
                f.Departure = reader["Departure"].ToString();
                f.Arrival = reader["Arrival"].ToString();
                f.Date = reader["FlightDate"].ToString();
                f.Time = reader["FlightTime"].ToString();
                f.TotalSeats = Convert.ToInt32(reader["TotalSeats"]);
                f.AvailableSeats = Convert.ToInt32(reader["AvailableSeats"]);

                flights.Add(f);
            }

            con.Close();

            return flights;
        }

        public FlightModel GetById(string id)
        {
            FlightModel f = null;

            SqlConnection con = new SqlConnection(connectionString);

            string query = "SELECT * FROM Flights WHERE FlightID = @id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                f = new FlightModel();

                f.FlightID = reader["FlightID"].ToString();
                f.Departure = reader["Departure"].ToString();
                f.Arrival = reader["Arrival"].ToString();
                f.Date = reader["FlightDate"].ToString();
                f.Time = reader["FlightTime"].ToString();
                f.TotalSeats = Convert.ToInt32(reader["TotalSeats"]);
                f.AvailableSeats = Convert.ToInt32(reader["AvailableSeats"]);
            }

            con.Close();

            return f;
        }

        public bool AddFlight(FlightModel f)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "INSERT INTO Flights (FlightID, Departure, Arrival, FlightDate, FlightTime, TotalSeats, AvailableSeats) VALUES (@FlightID, @Departure, @Arrival, @FlightDate, @FlightTime, @TotalSeats, @AvailableSeats)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@FlightID", f.FlightID);
            cmd.Parameters.AddWithValue("@Departure", f.Departure);
            cmd.Parameters.AddWithValue("@Arrival", f.Arrival);
            cmd.Parameters.AddWithValue("@FlightDate", f.Date);
            cmd.Parameters.AddWithValue("@FlightTime", f.Time);
            cmd.Parameters.AddWithValue("@TotalSeats", f.TotalSeats);
            cmd.Parameters.AddWithValue("@AvailableSeats", f.AvailableSeats);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                con.Close();
                return true;
            }
            else
            {
                con.Close();
                return false;
            }
        }

        public bool UpdateFlight(string oldId, FlightModel f)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "UPDATE Flights SET FlightID=@FlightID, Departure=@Departure, Arrival=@Arrival, FlightDate=@FlightDate, FlightTime=@FlightTime, TotalSeats=@TotalSeats, AvailableSeats=@AvailableSeats WHERE FlightID=@oldId";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@FlightID", f.FlightID);
            cmd.Parameters.AddWithValue("@Departure", f.Departure);
            cmd.Parameters.AddWithValue("@Arrival", f.Arrival);
            cmd.Parameters.AddWithValue("@FlightDate", f.Date);
            cmd.Parameters.AddWithValue("@FlightTime", f.Time);
            cmd.Parameters.AddWithValue("@TotalSeats", f.TotalSeats);
            cmd.Parameters.AddWithValue("@AvailableSeats", f.AvailableSeats);
            cmd.Parameters.AddWithValue("@oldId", oldId);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                con.Close();
                return true;
            }
            else
            {
                con.Close();
                return false;
            }
        }

        public bool DeleteFlight(string id)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "DELETE FROM Flights WHERE FlightID = @id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                con.Close();
                return true;
            }
            else
            {
                con.Close();
                return false;
            }
        }

        public bool UpdateAvailableSeats(string id, int availableSeats)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "UPDATE Flights SET AvailableSeats = @AvailableSeats WHERE FlightID = @id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@AvailableSeats", availableSeats);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                con.Close();
                return true;
            }
            else
            {
                con.Close();
                return false;
            }
        }
    }
}
