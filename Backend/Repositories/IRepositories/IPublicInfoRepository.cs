using Backend.DTOs;
using Backend.Models;

namespace Backend.Repositories.IRepositories
{
    public interface IPublicInfoRepository
    {
        public Task<UserPageDTO> GetPageInfo(string guid);
    }
}
