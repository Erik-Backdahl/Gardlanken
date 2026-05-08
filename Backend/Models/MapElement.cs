using System.ComponentModel.DataAnnotations;
using NetTopologySuite.Geometries;

public class MapElement
{
    [Key]
    [MaxLength(36)]
    public required string MapElementGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string PlaceOfBusinessGuid { get; set; }
    public PlaceOfBusiness PlaceOfBusinessNavigation { get; set; } = null!;
    public Point? Location { get; set; }
}