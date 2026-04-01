using System.ComponentModel.DataAnnotations;

public class Product
{
    [Key]
    public Guid ProductGuid { get; set; }
    public Guid OwnerGuid { get; set; }
    public required Producer Owner { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = null!;

    [MaxLength(5000)]
    public string? ImagePath { get; set; }

    public decimal PriceSek { get; set; }

    public int CategoryId { get; set; }
    public required Category CategoryNavigation { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }

    public bool InStock { get; set; } = true;
}