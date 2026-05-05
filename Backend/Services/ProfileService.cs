using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Routing.Matching;

namespace Backend.Services
{
    public class ProfileService : IProfileService
    {
        private IPublicInfoRepository publicInfoRepository;
        public ProfileService(IPublicInfoRepository _publicInfoRepository)
        {
            publicInfoRepository = _publicInfoRepository;
        }

        public async Task<UserPageDTO> GetPageInfo(string guid)
        {
            return await publicInfoRepository.GetPageInfo(guid);
        }
    }
}