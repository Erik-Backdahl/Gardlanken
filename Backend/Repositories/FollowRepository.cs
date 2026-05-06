using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public class FollowRepository : IFollowRepository
{
    private readonly MaakerDbContext dbContext;

    public FollowRepository(MaakerDbContext _dbContext)
    {
        dbContext = _dbContext;
    }

    public async Task NewFollow(string originGuid, string targetGuid)
    {
        var isProducer = await dbContext.DomainUsers
            .AnyAsync(u => u.UserGuid == targetGuid);

        if (isProducer)
        {
            var exists = await dbContext.FollowProducers
                .AnyAsync(f => f.OriginGuid == originGuid && f.FollowedId == targetGuid);

            if (exists)
                throw new InvalidOperationException("Follow already exists");
                
            var follow = new FollowProducer
            {
                FollowGuid = Guid.NewGuid().ToString(),
                OriginGuid = originGuid,
                FollowedId = targetGuid
            };

            dbContext.FollowProducers.Add(follow);
        }
        else
        {
            var exists = await dbContext.FollowPlaceOfBusinesses
                .AnyAsync(f => f.OriginGuid == originGuid && f.FollowedId == targetGuid);

            if (exists)
                throw new InvalidOperationException("Follow already exists");

            var follow = new FollowPlaceOfBusiness
            {
                FollowGuid = Guid.NewGuid().ToString(),
                OriginGuid = originGuid,
                FollowedId = targetGuid
            };

            dbContext.FollowPlaceOfBusinesses.Add(follow);
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteFollow(string originGuid, string targetGuid)
    {
        var producerFollow = await dbContext.FollowProducers
            .FirstOrDefaultAsync(f => f.OriginGuid == originGuid && f.FollowedId == targetGuid);

        if (producerFollow != null)
        {
            dbContext.FollowProducers.Remove(producerFollow);
            await dbContext.SaveChangesAsync();
            return;
        }

        var businessFollow = await dbContext.FollowPlaceOfBusinesses
            .FirstOrDefaultAsync(f => f.OriginGuid == originGuid && f.FollowedId == targetGuid);

        if (businessFollow != null)
        {
            dbContext.FollowPlaceOfBusinesses.Remove(businessFollow);
            await dbContext.SaveChangesAsync();
        }
    }
}