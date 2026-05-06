using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class GetProductDto
    {
        public string Title { get; set; } = null!;
        public string OwnerGuid { get; set; } = null!;
        public string? ImagePath { get; set;} 
        public string? Note { get; set; } = null!;
        public decimal PriceSek { get; set; } 
        public int CategoryId { get; set; } 
        public bool InStock { get; set; } = true; 


    }
}
