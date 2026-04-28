using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class CheckoutItem
    {
        [Key]
        public string CheckoutItemGuid { get; set; } = Guid.NewGuid().ToString();

        public required string CheckoutGuid { get; set; }
        public Checkout Checkout { get; set; } = null!;

        public required string ProductGuid { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; } = 1;
    }
}
