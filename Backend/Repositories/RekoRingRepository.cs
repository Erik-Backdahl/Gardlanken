using Backend.Models;
using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace Backend.Repositories
{
    public class RekoRingRepository : IRekoRingRepository
    {
        public MaakerDbContext dbContext;
        public RekoRingRepository(MaakerDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task<bool> CheckUserIsAdminOfRekoRing(string userGuid, string rekoRingGuid) =>
            await dbContext.RekoRings
                .Where(r => r.PlaceOfBusinessGuid == rekoRingGuid)
                .AnyAsync(r => r.Admins.Any(a => a.UserGuid == userGuid));
        public async Task JoinRekoRing(string userGuid, string rekoRingGuid)
        {
            var exists = await dbContext.RekoRings
                .AnyAsync(r => r.PlaceOfBusinessGuid == rekoRingGuid && r.Producers.Any(p => p.UserGuid == userGuid));

            if (exists)
                return;

            var rekoRing = await dbContext.RekoRings
                .Include(r => r.Producers)
                .SingleAsync(r => r.PlaceOfBusinessGuid == rekoRingGuid);

            var producer = await dbContext.Producers
            .SingleOrDefaultAsync(p => p.UserGuid == userGuid);

            if (producer == null)
                return;

            rekoRing.Producers.Add(producer);

            await dbContext.SaveChangesAsync();
        }
        public async Task LeaveRekoRing(string userGuid, string rekoRingGuid)
        {
            var rekoRing = await dbContext.RekoRings
                .Include(r => r.Producers)
                .SingleOrDefaultAsync(r => r.PlaceOfBusinessGuid == rekoRingGuid);

            if (rekoRing == null)
                return;

            var producer = rekoRing.Producers
                .FirstOrDefault(p => p.UserGuid == userGuid);

            if (producer == null)
                return;

            rekoRing.Producers.Remove(producer);

            await dbContext.SaveChangesAsync();
        }
        public async Task<List<RekoRingDto>> GetAllAsync()
        {
            var rekoRing = await dbContext.RekoRings
               .Include(r => r.Admins)
               .Include(r => r.Producers)
               .ToListAsync();

            var returnList = new List<RekoRingDto>();

            foreach (var ring in rekoRing)
            {

                var newEntry = new RekoRingDto
                {
                    Guid = ring.PlaceOfBusinessGuid,
                    Name = ring.Name,
                    Address = ring.Address,
                    Latitude = ring.Coordinates.Y,
                    Longitude = ring.Coordinates.X,
                    DistanceInMeters = 0,
                    NextPickup = ring.NextPickup,
                    PathToBackgroundPicture = ring.PathToBackgroundPicture
                };
                returnList.Add(newEntry);
            }
            return returnList;
        }

        public async Task<RekoRingDto?> GetByIdAsync(string id)
        {
            var rekoRing = await dbContext.RekoRings
                .FirstOrDefaultAsync(r => r.PlaceOfBusinessGuid == id);

            if (rekoRing == null)
                return null;

            return new RekoRingDto
            {
                Guid = rekoRing.PlaceOfBusinessGuid,
                Name = rekoRing.Name,
                Address = rekoRing.Address,
                Latitude = rekoRing.Coordinates.Y,
                Longitude = rekoRing.Coordinates.X,
                DistanceInMeters = 0,
                NextPickup = rekoRing.NextPickup,
                PathToBackgroundPicture = rekoRing.PathToBackgroundPicture
            };
        }
        public async Task<RekoRing> CreateAsync(RekoRing rekoRing)
        {
            dbContext.RekoRings.Add(rekoRing);

            await dbContext.SaveChangesAsync();

            return rekoRing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var rekoRing = await dbContext.RekoRings
                .FirstOrDefaultAsync(r => r.PlaceOfBusinessGuid == id);

            if (rekoRing == null)
                return false;

            dbContext.RekoRings.Remove(rekoRing);

            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
