using Backend.Repositories;

public class TestService : ITestservices
{
    private UserRepository _userRepository;
    public TestService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

        
    
    public Task CheckIfUserExists(DomainUser user) => throw new NotImplementedException();
    public Task<DomainUser> CreateNewUser() => throw new NotImplementedException();
    public Task<List<DomainUser>> GetAllUsers() => throw new NotImplementedException();
    public Task RemoveAUser(DomainUser userToDelete) => throw new NotImplementedException();
}
