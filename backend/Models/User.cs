namespace VulnerableECommerce.Models {
    public class User {
        public int Id { get; set; }
        public string Username { get; set; } // No input validation
        public string Password { get; set; } // Stored in plain text
        public string Role { get; set; } // No authorization checks
    }
}
