using NetTopologySuite.Geometries;

namespace Backend.Services.IServices
{
    public interface ILocationService
    {
        public Task<List<RekoRingDto>> GetCloseRekoRingsFromCoordinateAsync(Coordinate userCoordinate);
    }
}