using NetTopologySuite.Geometries;

namespace Backend.Repositories.IRepositories
{
    public interface ILocationRepository
    {
        Task<List<RekoRingDto>> GetCloseRekoRingsFromCoordinateAsync(Point userPoint);
    }
}