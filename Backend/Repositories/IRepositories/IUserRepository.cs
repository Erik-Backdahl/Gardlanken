using Backend.DTOs;

namespace Backend.Repositories.IRepositories
{
    public interface IUserRepository
    {
        public Task<bool> CheckIfEmailAlreadyRegistered(string email);
        public Task<User?> GetUserBySubjectId(string subjectId);
        public Task<PublicUserInfoDto> GetPublicUserInfo(Guid userGuid);
        public Task CreateNewUser(User newUser);
        public Task CreateNewProducer(Producer producerProfile);
        public Task UpdateUserDetails(CreateOrUpdateUserDTO userProfile);
        public Task DeleteUser(string subjectId);
    }
}
