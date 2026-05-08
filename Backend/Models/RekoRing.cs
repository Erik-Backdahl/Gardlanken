public class RekoRing : PlaceOfBusiness
{
    public ICollection<DomainUser> Admins { get; set; } = [];
    public ICollection<Producer> Producers { get; set; } = [];
    public DateTime NextPickup { get; set; }
    public required string PathToBackgroundPicture { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
}
