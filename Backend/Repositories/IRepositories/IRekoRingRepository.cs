using Backend.Models;
using Backend.DTOs;

namespace Backend.Repositories.IRepositories
{
    public interface IRekoRingRepository
    {
        public Task<bool> CheckUserIsAdminOfRekoRing(string userGuid, string rekoRingGuid);
        public Task JoinRekoRing(string userGuid, string rekoRingGuid);
        public Task LeaveRekoRing(string userGuid, string rekoRingGuid);

        public Task<List<RekoRingDto>> GetAllAsync();

        Task<RekoRingDto?> GetByIdAsync(string id);

        public Task<RekoRing> CreateAsync(RekoRing rekoRing);

        public Task<bool> DeleteAsync(string id);
    }
}
