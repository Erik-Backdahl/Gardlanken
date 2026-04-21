using System.ComponentModel.DataAnnotations;

public abstract class PlaceOfBusiness
{
    [Key]
    [MaxLength(36)]
    public required string PlaceOfBusinessGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public string? MapElementGuid { get; set; }
    public required MapElement MapElementNavigation { get; set; }
    [MaxLength(500)]
    public string? Address { get; set; }
    public Coordinate? Coordinates { get; set; } = new();

}
