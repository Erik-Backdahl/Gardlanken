
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;


namespace Backend.Repositories
{
   public class ReviewRepository : IReviewRepository
   {
       private readonly MaakerDbContext dbContext;


       public ReviewRepository(MaakerDbContext DbContext)
       {
           dbContext = DbContext;
       }


       public async Task<ReviewDto> CreateReview(Review review)
       {
           dbContext.Reviews.Add(review);


           await dbContext.SaveChangesAsync();


           return new ReviewDto
           {
               ProducerGuid = review.ProducerGuid,
               OriginGuid = review.OriginGuid,
               Rating = review.Rating,
               Content = review.Content
           };
       }


       public async Task<ReviewDto?> EditReview(string reviewGuid, Review updatedReview)
       {
           var review = await dbContext.Reviews
               .FirstOrDefaultAsync(r => r.ReviewGuid == reviewGuid);


           if (review == null)
               return null;


           review.Rating = updatedReview.Rating;
           review.Content = updatedReview.Content;


           await dbContext.SaveChangesAsync();


           return new ReviewDto
           {
               ProducerGuid = review.ProducerGuid,
               OriginGuid = review.OriginGuid,
               Rating = review.Rating,
               Content = review.Content
           };
       }


       public async Task<bool> DeleteReview(string reviewGuid)
       {
           var review = await dbContext.Reviews
               .FirstOrDefaultAsync(r => r.ReviewGuid == reviewGuid);


           if (review == null)
               return false;


           dbContext.Reviews.Remove(review);


           await dbContext.SaveChangesAsync();


           return true;
       }


       public async Task<List<ReviewDto>> GetReviewsForProducer(string producerGuid)
       {
           return await dbContext.Reviews
               .Where(r => r.ProducerGuid == producerGuid)
               .Select(r => new ReviewDto
               {
                   ProducerGuid = r.ProducerGuid,
                   OriginGuid = r.OriginGuid,
                   Rating = r.Rating,
                   Content = r.Content
               })
               .ToListAsync();
       }


       public async Task<List<ReviewDto>> GetReviewsByUser(string userGuid)
       {
           return await dbContext.Reviews
               .Where(r => r.OriginGuid == userGuid)
               .Select(r => new ReviewDto
               {
                   ProducerGuid = r.ProducerGuid,
                   OriginGuid = r.OriginGuid,
                   Rating = r.Rating,
                   Content = r.Content
               })
               .ToListAsync();
       }


       public async Task<Review?> GetReviewEntity(string reviewGuid)
       {
           return await dbContext.Reviews
               .FirstOrDefaultAsync(r => r.ReviewGuid == reviewGuid);
       }
   }
}
