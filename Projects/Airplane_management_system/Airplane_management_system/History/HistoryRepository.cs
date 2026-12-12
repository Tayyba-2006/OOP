
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Airplane_management_system.History
{
    // REPOSITORY LAYER
    public class HistoryRepository
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=AirManagemetDB;Trusted_Connection=True;";

        // READ: Load history
        public List<HistoryModel> LoadData()
        {
            List<HistoryModel> history = new List<HistoryModel>();

            SqlConnection con = new SqlConnection(connectionString);

            string query = "SELECT Action FROM History";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                HistoryModel h = new HistoryModel();

                h.Action = reader["Action"].ToString();

                history.Add(h);
            }

            con.Close();

            return history;
        }

        // WRITE: Save history
        public void SaveAction(string action)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string query = "INSERT INTO History (Action) VALUES (@action)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@action", action);

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                // History saved
            }
            else
            {
                // History not saved
            }

            con.Close();
        }
    }
}
