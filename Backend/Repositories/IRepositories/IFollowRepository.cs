using Backend.Models;

namespace Backend.Repositories.IRepositories
{
    public interface IFollowRepository
    {
        public Task NewFollow(string originGuid, string targetGuid);
        public Task DeleteFollow(string originGuid, string targetGuid);
    }
}
