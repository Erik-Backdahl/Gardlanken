using System.ComponentModel.DataAnnotations;

public class Product
{
    [Key]
    [MaxLength(36)]
    public string ProductGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string OwnerGuid { get; set; }
    public Producer OwnerNavigation { get; set; } = null!;

    [MaxLength(100)]
    public string Title { get; set; } = null!;
    public ICollection<OngoingOrder> OngoingOrders { get; set; } = [];

    [MaxLength(500)]
    public string? PathToDisplayImage { get; set; }

    public decimal PriceSek { get; set; }

    public ICollection<Category> Categories { get; set; } = [];

    [MaxLength(1000)]
    public string? Note { get; set; }
    public required ProductType ProductType { get; set; }
    public bool InStock { get; set; } = true;
    public required int Quantity { get; set; }
}
