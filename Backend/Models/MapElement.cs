using System.ComponentModel.DataAnnotations;

public class MapElement
{
    [Key]
    [MaxLength(36)]
    public required string MapElementGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string PlaceOfBusinessGuid { get; set; }
    public required PlaceOfBusiness PlaceOfBusinessNavigation { get; set; }
    public Coordinate Location { get; set; } = new();
}