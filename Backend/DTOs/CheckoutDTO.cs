namespace Backend.DTOs
{
    public class CheckoutDTO
    {
        public string CheckoutGuid { get; set; } = null!;
        public string UserGuid { get; set; } = null!;
        public List<CheckoutItemDTO> Items { get; set; } = new();
        public int TotalItems => Items.Sum(i => i.Quantity);
        public decimal TotalPrice => Items.Sum(i => i.Subtotal);
    }
}
