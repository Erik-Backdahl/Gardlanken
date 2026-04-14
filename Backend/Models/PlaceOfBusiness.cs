public abstract class PlaceOfBusiness
{
    public Guid MapElementGuid { get; set; }
    public required MapElement MapElementNavigation { get; set; }
    public string? Address { get; set; }
    public Coordinate Coordinates { get; set; } = new();

}
