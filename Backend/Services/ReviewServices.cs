using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;


namespace Backend.Services
{
   public class ReviewService : IReviewService
   {
       private readonly IReviewRepository _reviewRepository;


       public ReviewService(IReviewRepository reviewRepository)
       {
           _reviewRepository = reviewRepository;
       }


       public async Task<ReviewDto?> CreateReviewAsync(ReviewDto dto)
       {
           if (dto.Rating < 1 || dto.Rating > 5)
               throw new ArgumentException("Rating must be between 1 and 5");


           var review = new Review
           {
               ProducerGuid = dto.ProducerGuid,
               OriginGuid = dto.OriginGuid,
               Rating = dto.Rating,
               Content = dto.Content,
               OriginNavigation = null!,
               TargetNavigation = null!
           };


           return await _reviewRepository.CreateReview(review);
       }


       public async Task<ReviewDto?> UpdateReviewAsync(string reviewGuid, string currentUserGuid, ReviewDto dto)
       {
           var existingReview = await _reviewRepository.GetReviewEntity(reviewGuid);


           if (existingReview == null)
               return null;


           if (existingReview.OriginGuid != currentUserGuid)
               throw new UnauthorizedAccessException("You can only edit your own reviews");


           existingReview.Rating = dto.Rating;
           existingReview.Content = dto.Content;


           return await _reviewRepository.EditReview(reviewGuid, existingReview);
       }


       public async Task<bool> DeleteReviewAsync(string reviewGuid, string currentUserGuid)
       {
           var existingReview = await _reviewRepository.GetReviewEntity(reviewGuid);


           if (existingReview == null)
               return false;


           if (existingReview.OriginGuid != currentUserGuid)
               throw new UnauthorizedAccessException("You can only delete your own reviews");


           return await _reviewRepository.DeleteReview(reviewGuid);
       }


       public async Task<List<ReviewDto>> GetReviewsForProducerAsync(string producerGuid)
       {
           return await _reviewRepository.GetReviewsForProducer(producerGuid);
       }


       public async Task<List<ReviewDto>> GetReviewsByUserAsync(string userGuid)
       {
           return await _reviewRepository.GetReviewsByUser(userGuid);
       }
   }
}
