using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace task5_vanrise.Models
{
    public static class PhoneRepositoryDb
    {
        private static readonly string _conn =
            ConfigurationManager.ConnectionStrings["AppDbContext"]?.ConnectionString;

        // === GET ALL ===
        public static List<Phone> GetAll()
        {
            var list = new List<Phone>();
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "SELECT Id, Number, DeviceId FROM Phones", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Phone
                        {
                            Id = rdr.GetInt32(rdr.GetOrdinal("Id")),
                            Number = rdr.GetString(rdr.GetOrdinal("Number")),
                            DeviceId = rdr.GetInt32(rdr.GetOrdinal("DeviceId"))
                        });
                    }
                }
            }
            return list;
        }

        // === ADD ===
        public static Phone Add(string number, int deviceId)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Phone number cannot be null or empty.", nameof(number));
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "INSERT INTO Phones (Number, DeviceId) VALUES (@number, @deviceId); " +
                "SELECT SCOPE_IDENTITY();", con))
            {
                cmd.Parameters.AddWithValue("@number", number);
                cmd.Parameters.AddWithValue("@deviceId", deviceId);
                con.Open();
                var newId = Convert.ToInt32(cmd.ExecuteScalar());
                return new Phone
                {
                    Id = newId,
                    Number = number,
                    DeviceId = deviceId
                };
            }
        }

        // === DELETE ===
        public static bool Delete(int id)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "DELETE FROM Phones WHERE Id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                var rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // === EDIT ===
        public static Phone Update(int id, string newNumber, int newDeviceId)
        {
            if (string.IsNullOrWhiteSpace(newNumber))
                throw new ArgumentException("Phone number cannot be null or empty.", nameof(newNumber));
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "UPDATE Phones SET Number = @number, DeviceId = @deviceId WHERE Id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@number", newNumber);
                cmd.Parameters.AddWithValue("@deviceId", newDeviceId);
                con.Open();
                var rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected == 0)
                    return null;
                return new Phone
                {
                    Id = id,
                    Number = newNumber,
                    DeviceId = newDeviceId
                };
            }
        }

        public static Phone GetById(int id)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "SELECT Id, Number, DeviceId FROM Phones WHERE Id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Phone
                        {
                            Id = rdr.GetInt32(rdr.GetOrdinal("Id")),
                            Number = rdr.GetString(rdr.GetOrdinal("Number")),
                            DeviceId = rdr.GetInt32(rdr.GetOrdinal("DeviceId"))
                        };
                    }
                    return null;
                }
            }
        }
    }
}