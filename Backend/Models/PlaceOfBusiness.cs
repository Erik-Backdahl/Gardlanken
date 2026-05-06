using System.ComponentModel.DataAnnotations;

public abstract class PlaceOfBusiness
{
    [Key]
    [MaxLength(36)]
    public required string PlaceOfBusinessGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public string? MapElementGuid { get; set; }
    public ICollection<FollowPlaceOfBusiness> Followers { get; set; } = [];
    public MapElement MapElementNavigation { get; set; } = null!;
    [MaxLength(500)]
    public string? Address { get; set; }
    public Coordinate? Coordinates { get; set; } = new();

}
