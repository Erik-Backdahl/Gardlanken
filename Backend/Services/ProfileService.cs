using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Routing.Matching;

namespace Backend.Services
{
    public class ProfileService : IProfileService
    {
        private readonly INewUserRepository _newUserRepository;
        private readonly IFollowRepository _followRepository;
        private readonly IRekoRingRepository _rekoRingRepository;
        public ProfileService(
            INewUserRepository newUserRepository,
            IFollowRepository followRepository,
            IRekoRingRepository RekoRingRepository)
        {
            _newUserRepository = newUserRepository;
            _followRepository = followRepository;
            _rekoRingRepository = RekoRingRepository;
        }
        public Task<bool> UserIsAdmin(string userGuid, string rekoRingGuid) =>
            _rekoRingRepository.CheckUserIsAdminOfRekoRing(userGuid, rekoRingGuid);
        public async Task<UserPageDTO> GetPageInfo(string guid)
        {
            return await _newUserRepository.GetPageInfo(guid);
        }
        public async Task NewFollow(string originGuid, string targetGuid)
        {
            await _followRepository.NewFollow(originGuid, targetGuid);
        }
        public async Task DeleteFollow(string originGuid, string targetGuid)
        {
            await _followRepository.DeleteFollow(originGuid, targetGuid);
        }
        public async Task JoinRekoRing(string userGuid, string rekoRingGuid)
        {
            await _rekoRingRepository.JoinRekoRing(userGuid, rekoRingGuid);
        }
        public async Task LeaveRekoRing(string userGuid, string rekoRingGuid)
        {
            await _rekoRingRepository.LeaveRekoRing(userGuid, rekoRingGuid);
        }
    }
}