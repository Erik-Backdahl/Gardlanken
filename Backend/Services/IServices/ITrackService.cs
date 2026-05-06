using System.Threading.Tasks;

public interface ITrackService
{
    Task NewFollow(string originGuid, string targetGuid);
    Task DeleteFollow(string originGuid, string targetGuid);
    Task JoinRekoRing(string userGuid, string rekoRingGuid);
    Task LeaveRekoRing(string userGuid, string rekoRingGuid);
}