using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using Backend.DTOs;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IResult> CreateUser(CreateOrUpdateUserDTO userProfile, string subjectId)
    {
        var user = await _userRepository.GetUserBySubjectId(subjectId);

        if (user != null)
            throw new InvalidOperationException("User already exists");
        if(await _userRepository.CheckIfEmailAlreadyRegistered(userProfile.PrivateEmailAddress))
            throw new InvalidOperationException("Email already in use");

        // Initialize common User properties
        var newUser = new User
        {
            UserGuid = Guid.NewGuid(),
            SubjectId = subjectId,
            DisplayName = userProfile.DisplayName,
            EmailAddress = userProfile.PrivateEmailAddress,
            FirstName = userProfile.FirstName,
            LastName = userProfile.LastName,
            OptionalUserParameters = userProfile.OptionalUserParameters
        };

        if (userProfile.IsUser)
        {
            // Save as a regular User
            await _userRepository.CreateNewUser(newUser);
        }
        else
        {
            // Convert to Producer and save
            var newProducer = new Producer
            {
                UserGuid = newUser.UserGuid,
                SubjectId = newUser.SubjectId,
                DisplayName = newUser.DisplayName,
                EmailAddress = newUser.EmailAddress,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                OptionalUserParameters = newUser.OptionalUserParameters
            };
            await _userRepository.CreateNewProducer(newProducer);
        }

        return Results.Created();
    }
    public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid) => throw new NotImplementedException();
}