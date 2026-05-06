using Backend.DTOs;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Identity.Client;

namespace Backend.Services.IServices
{
    public interface IProfileService
    {
        Task<bool> UserIsAdmin(string userGuid, string rekoRingGuid);
        Task<UserPageDTO> GetPageInfo(string guid);
        Task NewFollow(string originGuid, string targetGuid);
        Task DeleteFollow(string originGuid, string targetGuid);
        Task JoinRekoRing(string userGuid, string rekoRingGuid);
        Task LeaveRekoRing(string userGuid, string rekoRingGuid);
    }
}