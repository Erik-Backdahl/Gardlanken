using Backend.Models;
using System.ComponentModel.DataAnnotations;

public class DomainUser
{
    [Key]
    [MaxLength(36)]
    public required string UserGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(100)]
    public required string DisplayName { get; set; } = "";
    [MaxLength(100)]
    public required string FirstName { get; set; }
    [MaxLength(100)]
    public required string LastName { get; set; }
    public string? PathToProfilePicture { get; set; }
    public string? PathToBackgroundPicture { get; set; }
    public ICollection<Review> CreatedReviews { get; set; } = [];
    public ICollection<FollowProducer> Following { get; set; } = [];
    public ICollection<FollowProducer> Followers { get; set; } = [];
    public ICollection<FollowPlaceOfBusiness> FollowingBusiness { get; set; } = [];
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public ICollection<OngoingOrder> OngoingOrders { get; set; } = [];
    public OptionalUserParameters OptionalUserParameters { get; set; } = new();
    public Checkout Checkout { get; set; } = new();
    public ICollection<RekoRing> CurrentAdmin { get; set; } = [];

}
