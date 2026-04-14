using System.ComponentModel.DataAnnotations;

public abstract class User
{
    [Key]
    public Guid UserGuid { get; set; }
    public required string Subject { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = null!;
    [MaxLength(100)]
    public string LastName { get; set; } = null!;
    public ICollection<Review> CreatedReviews { get; set; } = [];
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public ICollection<FollowProducer> Following { get; set; } = [];
    public ICollection<FollowProducer> Followers { get; set; } = [];
    
}
