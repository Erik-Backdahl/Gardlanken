using System.ComponentModel.DataAnnotations;
using NetTopologySuite.Geometries;

public abstract class PlaceOfBusiness
{
    [Key]
    [MaxLength(36)]
    public required string PlaceOfBusinessGuid { get; set; } = Guid.NewGuid().ToString();
    public required string Name { get; set; }
    [MaxLength(36)]
    public string? MapElementGuid { get; set; }
    public ICollection<FollowPlaceOfBusiness> Followers { get; set; } = [];
    public MapElement MapElementNavigation { get; set; } = null!;
    [MaxLength(500)]
    public required string Address { get; set; }
    public Point? Coordinates { get; set; }
}
