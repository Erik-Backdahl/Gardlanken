public class RekoRing : PlaceOfBusiness
{
    public ICollection<User> Admins { get; set; } = [];
    public ICollection<Producer> Producers { get; set; } = [];
    public DateTime NextPickup { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
}
