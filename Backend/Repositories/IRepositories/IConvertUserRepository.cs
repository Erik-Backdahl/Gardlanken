namespace Backend.Repositories.IRepositories
{
    public interface IConvertUserRepository
    {
        Task DeleteProducerAndAddDomainUser(Producer currentUser, DomainUser updatedUser);
        Task DeleteDomainUserAndAddProducer(DomainUser currentUser, Producer updatedUser);
    }
}
