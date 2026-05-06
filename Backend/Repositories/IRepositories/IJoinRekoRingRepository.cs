namespace Backend.Repositories.IRepositories
{
    public interface IJoinRekoRingRepository
    {
        public Task JoinRekoRing(string userGuid, string rekoRingGuid);
        public Task LeaveRekoRing(string userGuid, string rekoRingGuid);
    }
}