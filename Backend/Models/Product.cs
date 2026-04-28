using System.ComponentModel.DataAnnotations;

public class Product
{
    [Key]
    [MaxLength(36)]
    public required string ProductGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string OwnerGuid { get; set; }
    public required Producer OwnerNavigation { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = null!;
    public ICollection<OngoingOrder> OngoingOrders { get; set; } = [];

    [MaxLength(500)]
    public string? ImagePath { get; set; }

    public decimal PriceSek { get; set; }

    public int CategoryId { get; set; }
    public required Category CategoryNavigation { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }

    public bool InStock { get; set; } = true;
    public required string Quantity { get; set; }
}
