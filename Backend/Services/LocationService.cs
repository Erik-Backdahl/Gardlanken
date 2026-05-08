
using System.Globalization;
using System.Text.Json.Serialization;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using NetTopologySuite.Geometries;

namespace Backend.Services
{
    public class LocationService : ILocationService
    {
        private ILocationRepository _locationRepository;
        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }
        public async Task<List<RekoRingDto>> GetCloseRekoRingsFromCoordinateAsync(Coordinate userCoordinate)
        {
            var point = new Point(userCoordinate.Longitude, userCoordinate.Latitude) { SRID = 4326 };

            var result = await _locationRepository.GetCloseRekoRingsFromCoordinateAsync(point);
            return result;
        }
    }
}