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
                .SingleAsync(p => p.UserGuid == userGuid);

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
    }
}
