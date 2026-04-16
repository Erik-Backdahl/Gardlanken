using Backend.DTOs;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Backend.Repositories.IRepositories
{
    public interface IUserService
    {
        public Task<IResult> CreateUser(CreateOrUpdateUserDTO userProfile, string subjectId);
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid);
    }
}