namespace phonestore.Models
{
    // Stored in Session (JSON)
    public class CartItem
    {
        public int PhoneId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => Price * Quantity;
    }
}
