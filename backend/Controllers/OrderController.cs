using Microsoft.AspNetCore.Mvc;
using VulnerableECommerce.Models;

namespace VulnerableECommerce.Controllers {
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase {
        // No authentication, no authorization, insecure direct object reference
        [HttpPost]
        public IActionResult PlaceOrder([FromBody] Order order) {
            // No input validation, insecure deserialization
            // Not actually saving to DB for brevity
            return Ok(order);
        }
    }
}
