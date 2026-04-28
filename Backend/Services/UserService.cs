using Backend.DTOs;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<ApplicationUser?> GetApplicationUserByEmail(string email)
    {
        string normalizedEmail = email.ToUpper();
        return await _userRepository.GetUserByEmailAsync(normalizedEmail);
    }
    public Task<bool> DomainUserExistsAsync(string applicationUserId) =>
    _userRepository.DomainUserExistsBySubjectId(applicationUserId);
    public async Task CreateDomainUserForApplicationUserAsync(
    ApplicationUser user,
    CreateOrUpdateUserDTO publicUserInfo,
    string subjectId)
    {
        var existingUser = await _userRepository.GetUserBySubjectId(subjectId);

        if (existingUser == null)
            throw new InvalidOperationException("ApplicationUser doesnt exist");

        if (!await _userRepository.CheckIfEmailAlreadyRegistered(user.Email!.ToUpper(), existingUser.Id))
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

        await _userRepository.CreateNewUser(domainUser);
    }
    public Task<PublicUserInfoDto> GetPublicUserInfoAsync(Guid userGuid) => throw new NotImplementedException();
}
