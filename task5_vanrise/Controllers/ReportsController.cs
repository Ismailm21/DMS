using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks; // <-- Added
using System.Web.Http;

namespace task5_vanrise.Controllers
{
    [RoutePrefix("api/reports")]
    public class ReportsController : ApiController
    {
        private static readonly string _conn =
            ConfigurationManager.ConnectionStrings["AppDbContext"].ConnectionString;

        // GET: /api/reports/phoneNumbersStatus?deviceId=1&status=reserved
        [HttpGet, Route("phoneNumbersStatus")]
        public async Task<IHttpActionResult> GetPhoneNumbersStatusReport(int? deviceId = null, string status = null)
        {
            var results = new List<object>();

            // NOTE: The SQL is robust, using parameterized queries for deviceId and sanitized status.
            var baseSql = @"
               SELECT t.DeviceId,
                       t.DeviceName,
                       t.Status,
                       COUNT(*) AS Total
                FROM (
                    SELECT d.Id AS DeviceId,
                           d.Name AS DeviceName,
                           CASE WHEN EXISTS (
                                SELECT 1
                                FROM PhoneNumberReservations r
                                WHERE r.PhoneNumberId = p.Id
                                  AND r.BED <= GETDATE()
                                  AND (r.EED IS NULL OR r.EED > GETDATE())
                           ) THEN 'Reserved' ELSE 'Unreserved' END AS Status
                    FROM Phones p
                    INNER JOIN Devices d ON p.DeviceId = d.Id
                ) AS t
                WHERE 1 = 1
            ";

            var parameters = new List<SqlParameter>();
            var sql = baseSql;

            if (deviceId.HasValue)
            {
                sql += " AND t.DeviceId = @deviceId";
                parameters.Add(new SqlParameter("@deviceId", deviceId.Value));
            }

            if (!string.IsNullOrEmpty(status))
            {
                var s = status.Trim().ToLower();
                if (s == "reserved" || s == "unreserved")
                {
                    sql += " AND t.Status = @status";
                    parameters.Add(new SqlParameter("@status",
                        s == "reserved" ? "Reserved" : "Unreserved"));
                }
            }

            sql += " GROUP BY t.DeviceId, t.DeviceName, t.Status ORDER BY t.DeviceName, t.Status;";

            try
            {
                using (var con = new SqlConnection(_conn))
                {
                    await con.OpenAsync(); // Use Async
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());

                        using (var rdr = await cmd.ExecuteReaderAsync()) // Use Async
                        {
                            while (await rdr.ReadAsync()) // Use Async
                            {
                                results.Add(new
                                {
                                    Device = rdr["DeviceName"].ToString(),
                                    Status = rdr["Status"].ToString(),
                                    Count = (int)rdr["Total"]
                                });
                            }
                        }
                    }
                }
                return Ok(results);
            }
            catch (Exception ex)
            {
                // In a real application, log the exception and return a 500
                return InternalServerError(ex);
            }
        }
    }
}