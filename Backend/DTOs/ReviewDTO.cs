namespace Backend.DTOs
{
   public class ReviewDto
   {
       public string ProducerGuid { get; set; } = null!;


       public string OriginGuid { get; set; } = null!;


       public int Rating { get; set; }


       public string Content { get; set; }
   }
}
