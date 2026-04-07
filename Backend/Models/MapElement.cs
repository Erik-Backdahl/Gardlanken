using System.ComponentModel.DataAnnotations;

public class MapElement
{
    [Key]
    public Guid MapElementGuid { get; set; }
    public Guid PlaceOfBusinessGuid { get; set; }
    public PlaceOfBusiness PlaceOfBusinessNavigation { get; set; } = null!; public Coordinate Location { get; set; } = new();
}