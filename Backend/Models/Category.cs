using System.ComponentModel.DataAnnotations;

public class Category
{
    public int Id { get; set; }
    [MaxLength(100)]
    public string Title { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = [];
}