
using Backend.DTOs;


namespace Backend.Repositories.IRepositories
{
   public interface IReviewRepository
   {
       Task<ReviewDto> CreateReview(Review review);
       Task<ReviewDto> EditReview(string reviewGuid, Review updatedReview);
       Task<bool> DeleteReview(string reviewGuid);
       Task<List<ReviewDto>> GetReviewsForProducer(string producerGuid);
       Task<List<ReviewDto>> GetReviewsByUser(string userGuid);
       Task<Review?> GetReviewEntity(string reviewGuid);
   }
}
