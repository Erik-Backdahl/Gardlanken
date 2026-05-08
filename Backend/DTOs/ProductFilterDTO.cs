public class ProductFilterDTO
{
    public string? RekoRingGuid { get; set; }
    public string? OwnerGuid { get; set; }
    public string[]? Categories { get; set; }
    public decimal? MinPriceSek { get; set; }
    public decimal? MaxPriceSek { get; set; }
    public bool? InStock { get; set; }
    public ProductType? ProductType { get; set; }
    public int NumberOfProducts { get; set; } = 20;
}