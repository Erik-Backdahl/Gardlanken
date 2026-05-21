using Backend.Models;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;

namespace Backend.Services
{
    public class RekoRingService : IRekoRingService
    {
        private readonly IRekoRingRepository _repository;

        public RekoRingService(IRekoRingRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<RekoRingDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
       public async Task<RekoRingDto?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<RekoRing> CreateAsync(RekoRing rekoRing)
        {
            return await _repository.CreateAsync(rekoRing);
        }
        public async Task<bool> DeleteAsync(string id)
        {
            return await _repository.DeleteAsync(id);
        }
        public async Task<bool> CheckUserIsAdminOfRekoRing(string userGuid, string rekoRingGuid)
        {
            return await _repository.CheckUserIsAdminOfRekoRing(userGuid, rekoRingGuid);
        }
        public async Task JoinRekoRing(string userGuid, string rekoRingGuid)
        {
            await _repository.JoinRekoRing(userGuid, rekoRingGuid);
        }
        public async Task LeaveRekoRing(string userGuid, string rekoRingGuid)
        {
            await _repository.LeaveRekoRing(userGuid, rekoRingGuid);
        }
    }
}
