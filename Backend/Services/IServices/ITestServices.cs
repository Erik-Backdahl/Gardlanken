public interface ITestservices
{
    public Task<DomainUser>CreateNewUser();
    public Task<List<DomainUser>> GetAllUsers();
    public Task RemoveAUser(DomainUser userToDelete);
    public Task CheckIfUserExists(DomainUser user);
}

