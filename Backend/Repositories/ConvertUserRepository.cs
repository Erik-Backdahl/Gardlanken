using Backend.Repositories.IRepositories;
using Maaker.Data;

namespace Backend.Repositories
{
    public class ConvertUserRepository : IConvertUserRepository
    {
        private readonly MaakerDbContext _dbContext;

        public ConvertUserRepository(MaakerDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task DeleteProducerAndAddDomainUser(Producer currentUser, DomainUser updatedUser)
        {
            _dbContext.Producers.Remove(currentUser);
            _dbContext.DomainUsers.Add(updatedUser);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteDomainUserAndAddProducer(DomainUser currentUser, Producer updatedUser)
        {
            _dbContext.DomainUsers.Remove(currentUser);
            _dbContext.Producers.Add(updatedUser);
            await _dbContext.SaveChangesAsync();
        }
    }
}
