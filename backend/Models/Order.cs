namespace VulnerableECommerce.Models {
    public class Order {
        public int Id { get; set; }
        public int UserId { get; set; } // No authorization checks
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string ShippingAddress { get; set; } // No input validation
    }
}
