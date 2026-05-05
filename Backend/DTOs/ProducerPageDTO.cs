namespace Backend.DTOs
{
    public class ProducerPageDTO : UserPageDTO
    {
        public List<Product>? ProducerProducts { get; set; }
        //public string ReviewScore { get; set; } = "";
        public List<RekoRing>? MemberIn { get; set; }
    }
}


public class UserPageDTO
{
    public required string DisplayName { get; set; }
    public int GivenReviewsCount { get; set; }
    public int FollowingCount { get; set; }
    public int FollowersCount { get; set; }
    public OptionalUserParameters optionalUserParameters { get; set; } = new();
    public List<RekoRing> Admin { get; set; } = [];
}