using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace task5_vanrise.Models
{
    public class PhoneNumberReservationRepository : IDisposable
    {
        private readonly string _connectionString;

        public PhoneNumberReservationRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["AppDbContext"].ConnectionString;
        }

        // ---------- Get all reservations ----------
        public List<PhoneNumberReservation> GetAll()
        {
            var list = new List<PhoneNumberReservation>();
            const string query = @"
                SELECT 
                    r.Id, r.ClientId, r.PhoneNumberId, r.BED, r.EED,
                    p.Number AS Phone
                FROM PhoneNumberReservations r
                JOIN Phones p ON r.PhoneNumberId = p.Id;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(Map(reader));
                    }
                }
            }
            return list;
        }

        // ---------- Add reservation ----------
        public void Add(PhoneNumberReservation res)
        {
            if (res == null)
                throw new ArgumentNullException(nameof(res));

            // Ensure BED is current date and EED is null when creating
            res.BED = DateTime.Now;
            res.EED = null;

            const string insertQuery = @"
                INSERT INTO PhoneNumberReservations (ClientId, PhoneNumberId, BED, EED)
                VALUES (@ClientId, @PhoneNumberId, @BED, @EED);";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ClientId", res.ClientId);
                cmd.Parameters.AddWithValue("@PhoneNumberId", res.PhoneNumberId);
                cmd.Parameters.AddWithValue("@BED", res.BED);
                cmd.Parameters.AddWithValue("@EED", DBNull.Value);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected == 0)
                    throw new Exception("Failed to add phone reservation.");
            }
        }

        // ---------- Mark reservation as ended ----------
        public void Unreserve(int id)
        {
            const string query = "UPDATE PhoneNumberReservations SET EED = @EED WHERE Id = @Id;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@EED", DateTime.Now);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- Active reservations for a client ----------
        public List<PhoneNumberReservation> GetActive(int clientId)
        {
            var list = new List<PhoneNumberReservation>();
            const string query = @"
                SELECT 
                    r.Id, r.ClientId, r.PhoneNumberId, r.BED, r.EED,
                    p.Number AS Phone
                FROM PhoneNumberReservations r
                JOIN Phones p ON r.PhoneNumberId = p.Id
                WHERE r.ClientId = @ClientId
                AND r.EED IS NULL;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(Map(reader));
                    }
                }
            }
            return list;
        }

        // ---------- Helper method to map a SqlDataReader row to a PhoneNumberReservation object ----------
        private static PhoneNumberReservation Map(SqlDataReader reader)
        {
            return new PhoneNumberReservation
            {
                Id = (int)reader["Id"],
                ClientId = reader["ClientId"] as int? ?? 0,
                PhoneNumberId = (int)reader["PhoneNumberId"],
                BED = (DateTime)reader["BED"],
                EED = reader["EED"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["EED"],
                Phone = reader["Phone"].ToString()
            };
        }

        // Required by the IDisposable interface to properly clean up resources
        public void Dispose()
        {
            // The using blocks already handle disposing of the connection.
            // This method is now empty but is required by the interface.
        }
    }
}