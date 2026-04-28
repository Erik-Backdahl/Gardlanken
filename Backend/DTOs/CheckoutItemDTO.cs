namespace Backend.DTOs
{
    public class CheckoutItemDTO
    {
        public string ProductGuid { get; set; } = null!;
        public string CheckoutGuid { get; set; } = null!;
        public int Quantity { get; set; }
        public string? Title { get; set; }
        public decimal PriceSek { get; set; }
        public decimal Subtotal => PriceSek * Quantity;
    }
}
