using Backend.Repositories.IRepositories;
using Maaker.Data;
using NetTopologySuite.Geometries;
using Microsoft.EntityFrameworkCore;
public class LocationRepository : ILocationRepository
{
    private readonly MaakerDbContext _dbContext;

    public LocationRepository(MaakerDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<RekoRingDto>> GetCloseRekoRingsFromCoordinateAsync(Point userPoint)
    {
        var nearby = await _dbContext.RekoRings
            .Where(r => r.Coordinates != null && r.Coordinates.Distance(userPoint) <= 10000)
            .OrderBy(r => r.Coordinates!.Distance(userPoint))
            .Select(r => new RekoRingDto
            {
                Guid = r.PlaceOfBusinessGuid,
                Name = r.Name,
                Address = r.Address,
                Latitude = r.Coordinates!.Y,
                Longitude = r.Coordinates!.X,
                DistanceInMeters = r.Coordinates.Distance(userPoint),
                NextPickup = r.NextPickup,
                PathToBackgroundPicture = r.PathToBackgroundPicture
            })
            .ToListAsync();

        return nearby;
    }
}