using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class JoinRekoRingRepository : IJoinRekoRingRepository
    {
        public MaakerDbContext dbContext;
        public JoinRekoRingRepository(MaakerDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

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