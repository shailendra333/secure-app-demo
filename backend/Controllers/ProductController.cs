using Microsoft.AspNetCore.Mvc;
using VulnerableECommerce.Models;

namespace VulnerableECommerce.Controllers {
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase {
        private VulnerableDb _db = new VulnerableDb();

        [HttpGet]
        public IActionResult Get(string search = "") {
            // No input validation, SQL Injection possible
            var products = _db.GetProducts(search);
            return Ok(products);
        }
    }
}
