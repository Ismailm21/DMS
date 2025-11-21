using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using task5_vanrise.Models;

namespace task5_vanrise.Models
{
    public static class DeviceRepositoryDb
    {
        private static readonly string _conn =
            ConfigurationManager.ConnectionStrings["AppDbContext"]?.ConnectionString;

        // === GET ALL ===
        public static List<Device> GetAll()
        {
            var list = new List<Device>();
            if (string.IsNullOrEmpty(_conn))
                throw new InvalidOperationException("Database connection string 'DeviceDb' is missing or empty.");

            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("SELECT Id, Name FROM Devices", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Device
                        {
                            Id = rdr["Id"] != DBNull.Value ? Convert.ToInt32(rdr["Id"]) : 0,
                            Name = rdr["Name"] != DBNull.Value ? rdr["Name"].ToString() : string.Empty
                        });
                    }
                }
            }
            return list;
        }

        // === FILTER ===
        public static List<Device> FilterByName(string name)
        {
            var list = new List<Device>();
            if (string.IsNullOrEmpty(_conn))
                throw new InvalidOperationException("Database connection string 'DeviceDb' is missing or empty.");

            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "SELECT Id, Name FROM Devices WHERE Name LIKE @name", con))
            {
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Device
                        {
                            Id = rdr["Id"] != DBNull.Value ? Convert.ToInt32(rdr["Id"]) : 0,
                            Name = rdr["Name"] != DBNull.Value ? rdr["Name"].ToString() : string.Empty
                        });
                    }
                }
            }
            return list;
        }

        // === ADD ===
        public static Device Add(string name)
        {
            if (string.IsNullOrEmpty(_conn))
                throw new InvalidOperationException("Database connection string 'DeviceDb' is missing or empty.");

            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "INSERT INTO Devices (Name) OUTPUT INSERTED.Id VALUES (@name)", con))
            {
                cmd.Parameters.AddWithValue("@name", name ?? string.Empty);
                con.Open();
                var result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    throw new Exception("Failed to insert device.");
                var id = Convert.ToInt32(result);
                return new Device { Id = id, Name = name };
            }
        }

        // === UPDATE ===
        public static Device Update(int id, string name)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "UPDATE Devices SET Name=@name WHERE Id=@id", con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                return new Device { Id = id, Name = name };
            }
        }

        // === DELETE ===
        public static bool Delete(int id)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("DELETE FROM Devices WHERE Id=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}