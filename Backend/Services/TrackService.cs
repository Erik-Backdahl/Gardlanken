using Backend.Repositories.IRepositories;
using System.Threading.Tasks;

public class TrackService : ITrackService
{
    private readonly IFollowRepository followRepository;
    private readonly IJoinRekoRingRepository joinRekoRingRepository;

    public TrackService(IFollowRepository _followRepository, IJoinRekoRingRepository _joinRekoRingRepository)
    {
        followRepository = _followRepository;
        joinRekoRingRepository = _joinRekoRingRepository;
    }

    public async Task NewFollow(string originGuid, string targetGuid)
    {
        await followRepository.NewFollow(originGuid, targetGuid);
    }
    public async Task DeleteFollow(string originGuid, string targetGuid)
    {
        await followRepository.DeleteFollow(originGuid, targetGuid);
    }
    public async Task JoinRekoRing(string userGuid, string rekoRingGuid)
    {
        await joinRekoRingRepository.JoinRekoRing(userGuid, rekoRingGuid);
    }
    public async Task LeaveRekoRing(string userGuid, string rekoRingGuid)
    {
        await joinRekoRingRepository.LeaveRekoRing(userGuid, rekoRingGuid);
    }
}