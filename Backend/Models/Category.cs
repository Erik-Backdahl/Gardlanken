using System.ComponentModel.DataAnnotations;

public class Category
{
    public int Id { get; set; }
    [MaxLength(100)]
    public required string Title { get; set; }
    public ICollection<Product> Products { get; set; } = [];
}