namespace VulnerableECommerce.Models {
    public class Product {
        public int Id { get; set; }
        public string Name { get; set; } // No input validation
        public string Description { get; set; } // Vulnerable to XSS
        public decimal Price { get; set; }
    }
}
