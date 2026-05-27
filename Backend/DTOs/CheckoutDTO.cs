namespace Backend.DTOs
{
    public class CheckoutDTO
    {
        public string CheckoutGuid { get; set; } = null!;
        public string UserGuid { get; set; } = null!;
        public List<CheckoutItemDTO>? Items { get; set; } = new();
        public int TotalItems => Items != null ? Items.Sum(i => i.Quantity) : 0;
        public decimal TotalPrice => Items != null ? Items.Sum(i => i.Subtotal) : 0;
    }
}
