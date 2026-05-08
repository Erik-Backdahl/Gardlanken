using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Backend.DTOs
{
    public class CreateOrUpdateProductDTO
    {
        public string Title { get; set; } = null!;
        public string OwnerGuid { get; set; } = null!;
        public string? ImagePath { get; set; }
        public string? Note { get; set; } = null!;
        public decimal PriceSek { get; set; }
        public List<int> CategoryIds { get; set; } = [];
        public ProductType ProductType { get; set; }
        public bool InStock { get; set; } = true;
        public int Quantity { get; set; }


    }
}
