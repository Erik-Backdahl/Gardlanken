using Backend.DTOs;


namespace Backend.Services.IServices
{
   public interface IReviewService
   {
       Task<ReviewDto?> CreateReviewAsync(ReviewDto dto);


       Task<ReviewDto?> UpdateReviewAsync(string reviewGuid, string currentUserGuid, ReviewDto dto);


       Task<bool> DeleteReviewAsync(string reviewGuid, string currentUserGuid);


       Task<List<ReviewDto>> GetReviewsForProducerAsync(string producerGuid);


       Task<List<ReviewDto>> GetReviewsByUserAsync(string userGuid);
   }
}
