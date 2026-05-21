using Backend.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Backend.Repositories.IRepositories
{
    public interface INewUserRepository
    {
        public Task<UserPageDTO> GetPageInfo(string guid);
        public Task<bool> DomainUserExistsBySubjectId(string applicationUserId);
        public Task<bool> ApplicationUserExistsByDomainUserId(string domainUserId);
        public Task<bool> ProducerExistsByDomainUserId(string domainUserId);
        public Task<ApplicationUser?> GetUserByEmailAsync(string emailNormalized);
        public Task<bool> CheckIfEmailAlreadyRegistered(string email, string subjectId);
        public Task<ApplicationUser?> GetUserBySubjectId(string subjectId);
        public Task<ApplicationUser?> GetUserByDomainUserId(string domainUserId);
        public Task<DomainUser?> GetDomainUserbyDomainUserId(string domainUserId);
        public Task<Producer?> GetProducerByDomainUserId(string domainUserId);
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid);
        public Task CreateNewUser(DomainUser newUser);
        public Task UpdateUserDetails(CreateOrUpdateUserDTO userProfile);
        public Task DeleteUser(string subjectId);
    }
}
