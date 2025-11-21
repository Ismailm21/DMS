using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace task5_vanrise.Models
{
    public static class ClientRepositoryDb
    {
        private static readonly string _conn =
            ConfigurationManager.ConnectionStrings["AppDbContext"]?.ConnectionString;

        // === GET ALL ===
        public static List<Client> GetAll()
        {
            var list = new List<Client>();
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "SELECT Id, Name, Type, BirthDate FROM Clients", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Client
                        {
                            Id = rdr.GetInt32(rdr.GetOrdinal("Id")),
                            Name = rdr.GetString(rdr.GetOrdinal("Name")),
                            Type = (ClientType)rdr.GetInt32(rdr.GetOrdinal("Type")),
                            BirthDate = rdr.IsDBNull(rdr.GetOrdinal("BirthDate"))
                                         ? (DateTime?)null
                                         : rdr.GetDateTime(rdr.GetOrdinal("BirthDate"))
                        });
                    }
                }
            }
            return list;
        }
        
        // === FILTER BY NAME AND TYPE (both required) ===
        public static List<Client> FilterClients(string name, int type)
        {
            var list = new List<Client>();

            // SQL query: exact type match, name contains search text
            var sql = "SELECT Id, Name, Type, BirthDate FROM Clients " +
                      "WHERE Type = @type";

            if (!string.IsNullOrWhiteSpace(name))
                sql += " AND Name LIKE '%' + @name + '%'";

            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@type", type);

                if (!string.IsNullOrWhiteSpace(name))
                    cmd.Parameters.AddWithValue("@name", name);

                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {

                        var client = new Client
                        {
                            Id = rdr.GetInt32(0),
                            Name = rdr.GetString(1),
                            Type = (ClientType)rdr.GetInt32(2),
                            BirthDate = rdr.IsDBNull(3) ? (DateTime?)null : rdr.GetDateTime(3)
                        };

                        Console.WriteLine($"DB row - Id: {client.Id}, Name: {client.Name}, Type: {client.Type}");

                        list.Add(client);
                    }
                }
            }

            return list;
        }




        // === ADD ===
        public static Client Add(string name, ClientType type, DateTime? birthDate)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "INSERT INTO Clients (Name, Type, BirthDate) " +
                "OUTPUT INSERTED.Id VALUES (@name, @type, @birthDate)", con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@type", (int)type);
                cmd.Parameters.AddWithValue("@birthDate", (object)birthDate ?? DBNull.Value);

                con.Open();
                int id = (int)cmd.ExecuteScalar();
                return new Client { Id = id, Name = name, Type = type, BirthDate = birthDate };
            }
        }

        // === UPDATE ===
        public static Client Update(int id, string name, ClientType type, DateTime? birthDate)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(
                "UPDATE Clients SET Name=@name, Type=@type, BirthDate=@birthDate WHERE Id=@id", con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@type", (int)type);
                cmd.Parameters.AddWithValue("@birthDate", (object)birthDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
                return new Client { Id = id, Name = name, Type = type, BirthDate = birthDate };
            }
        }

        // === DELETE ===
        public static bool Delete(int id)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("DELETE FROM Clients WHERE Id=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

     
    }
}
