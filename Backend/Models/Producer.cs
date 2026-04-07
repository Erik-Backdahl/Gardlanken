public class Producer : Customer
{
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Review> ReceivedReviews { get; set; } = [];
}