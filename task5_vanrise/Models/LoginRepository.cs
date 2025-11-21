using System;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Configuration;
using System.Diagnostics;

namespace task5_vanrise.Repositories
{
    public class LoginRepository
    {
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["AppDbContext"].ConnectionString;

        /// Validates the user credentials by hashing the input password and checking 
        /// for a direct match in the database.
        /// <param name="username">The username provided by the user.</param>
        /// <param name="password">The plain-text password provided by the user.</param>
        /// <returns>True if credentials are valid, false otherwise.</returns>
        public bool ValidateUser(string username, string password)
        {
            var hash = Sha256(password);
            var count = 0;

            Debug.WriteLine($"[Login DEBUG] User: {username}, Generated Hash: {hash}");

            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Username=@user AND Password=@pass",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", hash);

                        count = (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging or monitoring purposes.
                System.Diagnostics.Debug.WriteLine($"Login query failed: {ex.Message}");
                return false;
            }

            return count > 0;
        }

        /// Computes the SHA256 hash of a string, represented as a lowercase hex string.
        
        private string Sha256(string text)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                // Convert byte array to a lowercase hexadecimal string.
                return string.Concat(bytes.Select(b => b.ToString("x2")));
            }
        }
    }
}