using System.ComponentModel.DataAnnotations;

public abstract class Customer : FollowableEntity
{
    [MaxLength(100)]
    public string FirstName { get; set; } = null!;
    [MaxLength(100)]
    public string LastName { get; set; } = null!;
    public ICollection<Review> CreatedReviews { get; set; } = [];
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}