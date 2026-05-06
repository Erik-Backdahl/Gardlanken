using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Routing.Matching;

namespace Backend.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUserRepository _userRepository;
        private readonly IFollowRepository _followRepository;
        private readonly IJoinRekoRingRepository _joinRekoRingRepository;
        public ProfileService(
            IUserRepository userRepository,
            IFollowRepository followRepository,
            IJoinRekoRingRepository joinRekoRingRepository)
        {
            _userRepository = userRepository;
            _followRepository = followRepository;
            _joinRekoRingRepository = joinRekoRingRepository;
        }

        public async Task<UserPageDTO> GetPageInfo(string guid)
        {
            return await _userRepository.GetPageInfo(guid);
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
            await _joinRekoRingRepository.JoinRekoRing(userGuid, rekoRingGuid);
        }
        public async Task LeaveRekoRing(string userGuid, string rekoRingGuid)
        {
            await _joinRekoRingRepository.LeaveRekoRing(userGuid, rekoRingGuid);
        }
    }
}