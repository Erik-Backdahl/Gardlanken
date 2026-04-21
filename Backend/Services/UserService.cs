using Backend.DTOs;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using Microsoft.AspNetCore.Identity;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task CreateDomainAndApplicationUserAsync(CreateOrUpdateUserDTO publicUserInfo, PrivateUserInfoDTO privateUserInfo)
    {
        var user = await _userRepository.GetUserBySubjectId(privateUserInfo.NameIdentifier);

        if (user != null)
            throw new InvalidOperationException("User already exists");
        if (await _userRepository.CheckIfEmailAlreadyRegistered(privateUserInfo.Email))
            throw new InvalidOperationException("Email already in use");

        string newUserGuid = Guid.NewGuid().ToString();

        var newApplicationUser = new ApplicationUser
        {
            DomainUserGuid = newUserGuid,
            Email = privateUserInfo.Email,
            NormalizedEmail = privateUserInfo.Email.ToUpper()
        };

        if (privateUserInfo.Password != null)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            newApplicationUser.PasswordHash = hasher.HashPassword(newApplicationUser, privateUserInfo.Password);
        }

        var domainUser = new DomainUser
        {
            UserGuid = newUserGuid,
            DisplayName = publicUserInfo.DisplayName,
            FirstName = publicUserInfo.FirstName,
            LastName = publicUserInfo.LastName
        };

        await _userRepository.CreateDomainAndApplicationUser(domainUser, newApplicationUser);
    }
    public Task<PublicUserInfoDto> GetPublicUserInfoAsync(Guid userGuid) => throw new NotImplementedException();
}
