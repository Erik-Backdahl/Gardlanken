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
            dbContext.ApplicationUsers.Any(u => u.Email == email);
        public async Task<ApplicationUser?> GetUserBySubjectId(string subjectId) =>
            await dbContext.ApplicationUsers.SingleOrDefaultAsync(u => u.Id == subjectId);
        public async Task CreateNewProducer(Producer producerProfile)
        {
            dbContext.Producers.Add(producerProfile);
            await dbContext.SaveChangesAsync();
        }
        public async Task CreateNewUser(DomainUser newUser)
        {
            dbContext.DomainUsers.Add(newUser);
            await dbContext.SaveChangesAsync();
        }
        public Task DeleteUser(string subjectId) => throw new NotImplementedException();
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
    }
}
