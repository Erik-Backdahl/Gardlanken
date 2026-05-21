using System.Net.Http.Headers;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class NewUserRepository : INewUserRepository
    {
        public MaakerDbContext dbContext;
        public NewUserRepository(MaakerDbContext DbContext)
        {
            dbContext = DbContext;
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
                .Include(p => p.FollowingBusiness)
                .SingleOrDefaultAsync(p => p.UserGuid == guid);

            if (producer != null)
            {
                return new ProducerPageDTO
                {
                    DisplayName = producer.DisplayName,
                    GivenReviewsCount = producer.CreatedReviews.Count,
                    FollowingCount = producer.Following.Count + producer.FollowingBusiness.Count,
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
                FollowingCount = user.Following.Count + user.FollowingBusiness.Count,
                FollowersCount = user.Followers.Count,
                optionalUserParameters = user.OptionalUserParameters,
                Admin = user.CurrentAdmin.ToList()
            };
        }
        public async Task<bool> CheckIfEmailAlreadyRegistered(string email, string subjectId)
        {
            return await dbContext.ApplicationUsers.AnyAsync(u => u.NormalizedEmail == email && u.Id == subjectId);

        }
        public async Task<bool> DomainUserExistsBySubjectId(string applicationUserId)
        {
            var appUser = await dbContext.ApplicationUsers
                .SingleOrDefaultAsync(u => u.Id == applicationUserId);

            return appUser?.DomainUserGuid != null;
        }
        public async Task<bool> ApplicationUserExistsByDomainUserId(string domainUserId)
        {
            var appUser = await dbContext.ApplicationUsers
                .SingleOrDefaultAsync(u => u.DomainUserGuid == domainUserId);
            return appUser != null;
        }
        public async Task<bool> ProducerExistsByDomainUserId(string domainUserId)
        {
            var producer = await dbContext.Producers
                .SingleOrDefaultAsync(u => u.UserGuid == domainUserId);
            return producer != null;
        }
        public async Task<ApplicationUser?> GetUserBySubjectId(string subjectId) =>
            await dbContext.ApplicationUsers.SingleOrDefaultAsync(u => u.Id == subjectId);
        public async Task<ApplicationUser?> GetUserByDomainUserId(string domainUserId) =>
            await dbContext.ApplicationUsers.Include(u => u.DomainUser).SingleOrDefaultAsync(u => u.DomainUserGuid == domainUserId);
        public async Task<DomainUser?> GetDomainUserbyDomainUserId(string domainUserId) =>
            await dbContext.DomainUsers.SingleOrDefaultAsync(u => u.UserGuid == domainUserId);
        public async Task<Producer?> GetProducerByDomainUserId(string domainUserId) =>
            await dbContext.Producers.SingleOrDefaultAsync(p => p.UserGuid == domainUserId);
        public async Task<ApplicationUser?> GetUserByEmailAsync(string emailNormalized) =>
            await dbContext.ApplicationUsers.SingleOrDefaultAsync(u => u.NormalizedEmail == emailNormalized);

        public async Task CreateNewUser(DomainUser newUser)
        {
            dbContext.DomainUsers.Add(newUser);
            await dbContext.SaveChangesAsync();
        }
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid) => throw new NotImplementedException();
        public Task UpdateUserDetails(CreateOrUpdateUserDTO userProfile) => throw new NotImplementedException();

        public async Task CreateDomainAndApplicationUser(DomainUser newDomainUser, ApplicationUser newApplicationUser)
        {
            try
            {
                await dbContext.Database.BeginTransactionAsync();

                if (newDomainUser.GetType() == typeof(DomainUser))
                    dbContext.DomainUsers.Add(newDomainUser);
                else
                    dbContext.Producers.Add((Producer)newDomainUser);

                dbContext.ApplicationUsers.Add(newApplicationUser);

                await dbContext.SaveChangesAsync();
                await dbContext.Database.CommitTransactionAsync();
            }
            catch
            {
                await dbContext.Database.RollbackTransactionAsync();
                throw;
            }
        }
        public async Task DeleteUser(string subjectId)
        {
            var user = await GetUserBySubjectId(subjectId);
            if (user != null)
            {
                dbContext.ApplicationUsers.Remove(user);
                await dbContext.SaveChangesAsync();
            }

        }
        public async Task<PublicUserInfoDto?> GetPublicUserInfo(string userGuid) =>
            await dbContext.DomainUsers
            .Where(u => u.UserGuid == userGuid)
            .Select(u => new PublicUserInfoDto
            {
                FirstName = u.FirstName,
                LastName = u.LastName,
                UserName = u.DisplayName,
                TotalReviews = u.CreatedReviews.Count(),
                OptionalUserParameters = u.OptionalUserParameters,
            })
            .SingleOrDefaultAsync();
        public async Task UpdateUserDetails(string userguid, CreateOrUpdateUserDTO userInfo)
        {
            var user = await dbContext.DomainUsers
                .SingleOrDefaultAsync(u => u.UserGuid == userguid);
            if (user != null)
            {
                user.FirstName = userInfo.FirstName;
                user.LastName = userInfo.LastName;
                user.DisplayName = userInfo.DisplayName;
            }
        }


        //Vi är inte säkera om tast<User> är rätt. När vi tar bort User kan man inte returnera.
        /* public async Task<User?> UpdateUserDetails(CreateOrUpdateUserDTO userProfile)
        {
            var user = await dbContext.Users
                .SingleOrDefaultAsync(u => u.EmailAddress == userProfile.PrivateEmailAddress);
            if (user != null)
            {
                user.FirstName = userProfile.FirstName;
                user.LastName = userProfile.LastName;
                user.DisplayName = userProfile.DisplayName;
                user.EmailAddress = userProfile.PrivateEmailAddress;

                await dbContext.SaveChangesAsync();
            }
        } */

        //Vi är inte säkera om tast<User> är rätt. När vi tar bort User kan man inte returnera.
        /* public async Task<ApplicationUser?> UpdateUserDetails(CreateOrUpdateUserDTO userProfile)
        {
            var user = await dbContext.Users
                .SingleOrDefaultAsync(u => u.EmailAddress == userProfile.PrivateEmailAddress);
            if (user != null)
            {
                user.FirstName = userProfile.FirstName;
                user.LastName = userProfile.LastName;
                user.DisplayName = userProfile.DisplayName;
                user.EmailAddress = userProfile.PrivateEmailAddress;

                await dbContext.SaveChangesAsync();
            }
            return user;
        }
 */
    }
}

