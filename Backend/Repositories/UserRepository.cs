using System.Net.Http.Headers;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        public MaakerDbContext dbContext;
        public UserRepository(MaakerDbContext DbContext)
        {
            dbContext = DbContext;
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
        public async Task<ApplicationUser?> GetUserBySubjectId(string subjectId) =>
            await dbContext.ApplicationUsers.SingleOrDefaultAsync(u => u.Id == subjectId);

        public async Task<ApplicationUser?> GetUserByEmailAsync(string emailNormalized) =>
            await dbContext.ApplicationUsers.SingleOrDefaultAsync(u => u.NormalizedEmail == emailNormalized);

        public async Task CreateNewUser(DomainUser newUser)
        {
            dbContext.DomainUsers.Add(newUser);
            await dbContext.SaveChangesAsync();
        }
        public Task DeleteUser(string subjectId) => throw new NotImplementedException();
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid) => throw new NotImplementedException();
        public Task UpdateUserDetails(CreateOrUpdateUserDTO userProfile) => throw new NotImplementedException();

    }
}
