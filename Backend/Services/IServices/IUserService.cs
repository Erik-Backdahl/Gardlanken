using Backend.DTOs;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Backend.Services.IServices
{
    public interface IUserService
    {
        Task<bool> DomainUserExistsAsync(string applicationUserId);
        public Task<ApplicationUser?> GetApplicationUserByEmail(string email);
        public Task CreateDomainUserForApplicationUserAsync(ApplicationUser user, CreateOrUpdateUserDTO publicUserInfo, string subjectId);
        public Task<PublicUserInfoDto> GetPublicUserInfoAsync(Guid userGuid);
    }
}