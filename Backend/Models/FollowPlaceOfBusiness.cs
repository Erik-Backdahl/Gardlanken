using System.ComponentModel.DataAnnotations;

public class FollowPlaceOfBusiness
{
    [Key]
    public Guid FollowGuid { get; set; }
    public Guid OriginGuid { get; set; }
    public User OriginNavigation { get; set; } = null!;
    public Guid FollowedId { get; set; }
    public PlaceOfBusiness FollowedNavigation { get; set; } = null!;
}
