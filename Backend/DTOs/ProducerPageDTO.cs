namespace Backend.DTOs
{
    public class ProducerPageDTO : UserPageDTO
    {
        public List<Product>? ProducerProducts { get; set; }
        //public string ReviewScore { get; set; } = "";
        public List<RekoRing>? MemberIn { get; set; }
    }
}


