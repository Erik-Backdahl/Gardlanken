using Backend.Repositories;
using Backend.Repositories.IRepositories;

public class TestService : ITestservices
{
    private INewUserRepository _newUserRepository;
    public TestService(INewUserRepository userRepository)
    {
        _newUserRepository = userRepository;
    }

        
    
    public Task CheckIfUserExists(DomainUser user) => throw new NotImplementedException();
    public Task<DomainUser> CreateNewUser() => throw new NotImplementedException();
    public Task<List<DomainUser>> GetAllUsers() => throw new NotImplementedException();
    public Task RemoveAUser(DomainUser userToDelete) => throw new NotImplementedException();
}
