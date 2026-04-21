public class Producer : DomainUser
{
    public ICollection<OngoingOrder> OrdersPending { get; set; } = [];
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Review> ReceivedReviews { get; set; } = [];
}
