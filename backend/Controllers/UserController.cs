using Microsoft.AspNetCore.Mvc;
using VulnerableECommerce.Models;

namespace VulnerableECommerce.Controllers {
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase {
        private VulnerableDb _db = new VulnerableDb();

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user) {
            // No input validation, password stored in plain text, no cryptography
            _db.AddUser(user);
            return Ok();
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User user) {
            // Broken authentication, no token, no rate limiting, cryptographic failure
            var dbUser = _db.GetUser(user.Username);
            if (dbUser != null && dbUser.Password == user.Password) {
                return Ok(dbUser);
            }
            return Unauthorized();
        }

        [HttpGet("all")]
        public IActionResult GetAllUsers() {
            // Broken access control: anyone can get all users
            var users = _db.GetAllUsers();
            return Ok(users);
        }
    }
}
