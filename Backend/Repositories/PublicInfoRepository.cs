using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class PublicInfoRepository : IPublicInfoRepository
    {
        public MaakerDbContext dbContext;
        public PublicInfoRepository(MaakerDbContext DbContext)
        {
            dbContext = DbContext;
        }
        public async Task<bool> IsProducer(string guid)
        {
            return await dbContext.Producers
                .AnyAsync(p => p.UserGuid == guid);
        }
        public async Task<UserPageDTO> GetPageInfo(string guid)
        {
            var producer = await dbContext.Producers
                .Include(p => p.Products)
                .Include(p => p.RekoRings)
                .Include(p => p.CurrentAdmin)
                .Include(p => p.CreatedReviews)
                .Include(p => p.Following)
                .Include(p => p.Followers)
                .SingleOrDefaultAsync(p => p.UserGuid == guid);

            if (producer != null)
            {
                return new ProducerPageDTO
                {
                    DisplayName = producer.DisplayName,
                    GivenReviewsCount = producer.CreatedReviews.Count,
                    FollowingCount = producer.Following.Count,
                    FollowersCount = producer.Followers.Count,
                    optionalUserParameters = producer.OptionalUserParameters,
                    Admin = producer.CurrentAdmin.ToList(),
                    ProducerProducts = producer.Products.ToList(),
                    MemberIn = producer.RekoRings.ToList()
                };
            }

            var user = await dbContext.DomainUsers
                .Include(u => u.CurrentAdmin)
                .Include(u => u.CreatedReviews)
                .Include(u => u.Following)
                .Include(u => u.Followers)
                .SingleAsync(u => u.UserGuid == guid);

            return new UserPageDTO
            {
                DisplayName = user.DisplayName,
                GivenReviewsCount = user.CreatedReviews.Count,
                FollowingCount = user.Following.Count,
                FollowersCount = user.Followers.Count,
                optionalUserParameters = user.OptionalUserParameters,
                Admin = user.CurrentAdmin.ToList()
            };
        }
    }
}