using Backend.Models;
using Backend.DTOs;

namespace Backend.Services.IServices
{
    public interface IRekoRingService
    {
        Task<List<RekoRingDto>> GetAllAsync();

        Task<RekoRingDto?> GetByIdAsync(string id);

        Task<RekoRing> CreateAsync(RekoRing rekoRing);

        Task<bool> DeleteAsync(string id);

        Task<bool> CheckUserIsAdminOfRekoRing(string userGuid, string rekoRingGuid);

        Task JoinRekoRing(string userGuid, string rekoRingGuid);

        Task LeaveRekoRing(string userGuid, string rekoRingGuid);
    }
}
