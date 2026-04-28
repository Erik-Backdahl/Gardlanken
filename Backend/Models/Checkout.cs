using System.ComponentModel.DataAnnotations;
namespace Backend.Models
{
    public class Checkout
    {
        [Key]
        public string CheckoutGuid { get; set; } = Guid.NewGuid().ToString();

        public string UserGuid { get; set; } = "";
        public DomainUser User { get; set; } = null!;

        public ICollection<CheckoutItem> Items { get; set; } = new List<CheckoutItem>();
    }
}
