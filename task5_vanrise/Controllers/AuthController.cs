using System; // Added for DateTime usage in FormsAuthenticationTicket
using System.Web.Http;
using task5_vanrise.Repositories;
using System.Web.Security; // Required for FormsAuthentication
using System.Web; // Required for HttpContext

namespace task5_vanrise.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        // WARNING: This repository is instantiated directly. 
        // We assume the internal configuration/connection string logic is now fixed.
        private readonly LoginRepository _repo = new LoginRepository();

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous] // CRITICAL: Allows this API endpoint to be hit without a prior Forms Auth cookie
        public IHttpActionResult Login(LoginDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Password))
                return BadRequest("Invalid request");

            bool isValid = false;

            try
            {
                // The validation call is wrapped in a try/catch to prevent the repository failure
                // from returning a generic 500 status.
                isValid = _repo.ValidateUser(dto.Username, dto.Password);

                if (isValid)
                {
                    // --- CRITICAL FIX: MANUALLY CREATE AND SET THE FORMS AUTHENTICATION COOKIE ---

                    // 1. Create the Forms Authentication Ticket.
                    FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                        1,                                       // version
                        dto.Username,                            // user name
                        DateTime.Now,                            // issue time
                        DateTime.Now.AddMinutes(30),             // expiration time (adjust as needed)
                        false,                                   // persistent (false for session cookie)
                        dto.Username                             // user data (can be roles/user ID)
                    );

                    // 2. Encrypt the ticket.
                    string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                    // 3. Create the cookie and add it to the response.
                    // This cookie is what the Forms Authentication module looks for 
                    // when the user attempts to access protected pages like /Home/Index.
                    HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                    HttpContext.Current.Response.Cookies.Add(authCookie);

                    // Return success and username. The client can now redirect to a protected page.
                    return Ok(new { success = true, username = dto.Username });
                }
                else
                {
                    // Return Unauthorized on failure (correct API behavior)
                    return Unauthorized();
                }
            }
            catch (Exception ex)
            {
                // Log the exception details on the server side for debugging
                System.Diagnostics.Debug.WriteLine($"Login failed with error: {ex.Message}");

                // Instead of throwing a 500, return a specific error for API failure.
                return BadRequest("Server failed to process login request. Check server logs for details.");
            }
        }

        [HttpPost]
        [Route("Logout")]
        [AllowAnonymous]
        public IHttpActionResult Logout()
        {
            try
            {
                // 1. Clear the Forms Authentication ticket/cookie
                FormsAuthentication.SignOut();

                // 2. (Optional, but safe) Ensure the cookie is destroyed on the client
                if (HttpContext.Current != null)
                {
                    var authCookie = HttpContext.Current.Response.Cookies[FormsAuthentication.FormsCookieName];
                    if (authCookie != null)
                    {
                        authCookie.Expires = DateTime.Now.AddDays(-1); // Set to expire immediately
                    }

                    // 3. Clear server-side session
                    if (HttpContext.Current.Session != null)
                    {
                        HttpContext.Current.Session.Abandon();
                    }
                }

                return Ok(new { success = true, message = "Logout successful." });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout failed with error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        public class LoginDto
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }
    }
}
