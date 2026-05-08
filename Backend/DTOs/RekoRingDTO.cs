// Create a DTO that only has what the frontend needs
public class RekoRingDto
{
    public required string Guid { get; set; }
    public required string Name { get; set; }
    public string? Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double DistanceInMeters { get; set; }
    public DateTime NextPickup { get; set; }
    public required string PathToBackgroundPicture { get; set; }
}