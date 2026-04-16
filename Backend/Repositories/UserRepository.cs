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
        public async Task<bool> CheckIfEmailAlreadyRegistered(string email) =>
            dbContext.Users.Any(u => u.EmailAddress == email);
        public async Task<User?> GetUserBySubjectId(string subjectId) =>
            await dbContext.Users.SingleOrDefaultAsync(u => u.SubjectId == subjectId);
        public async Task CreateNewProducer(Producer producerProfile)
        {
            dbContext.Producers.Add(producerProfile);
            await dbContext.SaveChangesAsync();
        }
        public async Task CreateNewUser(User newUser)
        {
            dbContext.Users.Add(newUser);
            await dbContext.SaveChangesAsync();
        }
        public Task DeleteUser(string subjectId) => throw new NotImplementedException();
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid) => throw new NotImplementedException();
        public Task UpdateUserDetails(CreateOrUpdateUserDTO userProfile) => throw new NotImplementedException();
    }
}
