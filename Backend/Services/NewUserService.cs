using Backend.DTOs;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

public class NewUserService : INewUserService
{
    private readonly INewUserRepository _newUserRepository;

    public NewUserService(INewUserRepository newUserRepository)
    {
        _newUserRepository = newUserRepository;
    }
    public async Task<ApplicationUser?> GetApplicationUserByEmail(string email)
    {
        string normalizedEmail = email.ToUpper();
        return await _newUserRepository.GetUserByEmailAsync(normalizedEmail);
    }
    public Task<bool> DomainUserExistsAsync(string applicationUserId) =>
        _newUserRepository.DomainUserExistsBySubjectId(applicationUserId);
    public async Task CreateDomainUserForApplicationUserAsync(
    ApplicationUser user,
    CreateOrUpdateUserDTO publicUserInfo,
    string subjectId)
    {
        var existingUser = await _newUserRepository.GetUserBySubjectId(subjectId);

        if (existingUser == null)
            throw new InvalidOperationException("ApplicationUser doesnt exist");

        if (!await _newUserRepository.CheckIfEmailAlreadyRegistered(user.Email!.ToUpper(), existingUser.Id))
            throw new InvalidOperationException("Email already in use");

        var newUserGuid = Guid.NewGuid().ToString();

        user.DomainUserGuid = newUserGuid;

        var domainUser = new DomainUser
        {
            UserGuid = newUserGuid,
            DisplayName = publicUserInfo.DisplayName,
            FirstName = publicUserInfo.FirstName,
            LastName = publicUserInfo.LastName
        };

        await _newUserRepository.CreateNewUser(domainUser);
    }
}
