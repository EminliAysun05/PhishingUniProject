using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace FishingUniProject.Controllers
{
    public class LoginController : Controller
    {
        private static List<LoginRequest> _logins = new List<LoginRequest>();

        // POST /login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Fullname) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Fullname and Password required.");

            // Email boş ola bilər
            _logins.Add(request);
            return Ok(_logins);
        }

        // GET /logins
        [HttpGet("logins")]
        public IActionResult GetAllLogins()
        {
            return Ok(_logins);
        }
        // DELETE /login?email={email}
        [HttpDelete("login")]
        public IActionResult DeleteLogin([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("Email required to delete a login.");

            var login = _logins.FirstOrDefault(l => l.Email == email);
            if (login == null)
                return NotFound("Login not found.");

            _logins.Remove(login);
            return Ok(_logins);

        }
    }
    public class LoginRequest
    {
        public string Fullname { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
