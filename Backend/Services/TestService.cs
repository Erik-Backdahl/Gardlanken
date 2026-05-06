using Backend.Repositories;

public class TestService : ITestservices
{
    private UserRepository userRepository;
    public TestService(UserRepository UserRepository)
    {
        userRepository = UserRepository ;
    }

        
    
    public Task CheckIfUserExists(DomainUser user) => throw new NotImplementedException();
    public Task<DomainUser> CreateNewUser() => throw new NotImplementedException();
    public Task<List<DomainUser>> GetAllUsers() => throw new NotImplementedException();
    public Task RemoveAUser(DomainUser userToDelete) => throw new NotImplementedException();
}
