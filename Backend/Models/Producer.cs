public class Producer : User
{
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Review> ReceivedReviews { get; set; } = [];
}
