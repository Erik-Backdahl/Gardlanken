using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class ProductLimitedInfoDTO
    {
        public required string ProductGuid { get; set; }
        public string Title { get; set; } = null!;
        public string OwnerGuid { get; set; } = null!;
        public string? ImagePath { get; set; }
        public decimal PriceSek { get; set; }
        public List<Category> Categories { get; set; } = [];
        public bool InStock { get; set; } = true;
    }
}
