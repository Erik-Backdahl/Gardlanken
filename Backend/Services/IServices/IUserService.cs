using Backend.DTOs;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Backend.Services.IServices
{
    public interface IUserService
    {
        public Task CreateDomainAndApplicationUserAsync(CreateOrUpdateUserDTO publicUserInfo, PrivateUserInfoDTO privateUserInfo);
        public Task<PublicUserInfoDto> GetPublicUserInfoAsync(Guid userGuid);
    }
}