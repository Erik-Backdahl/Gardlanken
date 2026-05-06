namespace Backend.Repositories.IRepositories
{
    public interface IRekoRingRepository
    {
        public Task<bool> CheckUserIsAdminOfRekoRing(string userGuid, string rekoRingGuid);
        public Task JoinRekoRing(string userGuid, string rekoRingGuid);
        public Task LeaveRekoRing(string userGuid, string rekoRingGuid);
    }
}