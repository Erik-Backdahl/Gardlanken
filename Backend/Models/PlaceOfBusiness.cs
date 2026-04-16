using System.ComponentModel.DataAnnotations;

public abstract class PlaceOfBusiness
{
    [Key]
    public Guid BusinessGuid { get; set; }
    public Guid MapElementGuid { get; set; }
    public required MapElement MapElementNavigation { get; set; }
    public string? Address { get; set; }
    public Coordinate Coordinates { get; set; } = new();

}
