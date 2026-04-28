using Backend.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Backend.Repositories.IRepositories
{
    public interface IUserRepository
    {
        public Task CreateDomainAndApplicationUser(DomainUser domainUser, ApplicationUser applicationUser);
        public Task<bool> CheckIfEmailAlreadyRegistered(string email);
        public Task<ApplicationUser?> GetUserBySubjectId(string subjectId);
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid);
        public Task CreateNewUser(DomainUser newUser);
        public Task CreateNewProducer(Producer producerProfile);
        public Task UpdateUserDetails(CreateOrUpdateUserDTO userProfile);
        public Task DeleteUser(string subjectId);
    }
}
