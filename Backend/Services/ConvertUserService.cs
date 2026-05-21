using Backend.Repositories.IRepositories;
using Backend.Services.IServices;

namespace Backend.Services
{
    public class ConvertUserService : IConvertUserService
    {
        private readonly IConvertUserRepository _convertUserRepository;
        private readonly INewUserRepository _newUserRepository;

        public ConvertUserService(IConvertUserRepository convertUserRepo, INewUserRepository newUserRepository)
        {
            _convertUserRepository = convertUserRepo;
            _newUserRepository = newUserRepository;
        }

        public async Task ConvertToUserAsync(string domainUserId)
        {
            var appUser = await _newUserRepository.ApplicationUserExistsByDomainUserId(domainUserId);
            if (!appUser)
            {
                throw new ArgumentException("Current user has an invalid DomainUserId, or there's more than one application user with the same domain user id.");
            }

            var currentUser = await _newUserRepository.GetProducerByDomainUserId(domainUserId) ?? throw new ArgumentException("User is already a regular user.");

            var updatedUser = new DomainUser
            {
                UserGuid = currentUser.UserGuid,
                DisplayName = currentUser.DisplayName,
                FirstName = currentUser.FirstName,
                LastName = currentUser.LastName,
                PathToProfilePicture = currentUser.PathToProfilePicture,
                PathToBackgroundPicture = currentUser.PathToBackgroundPicture,
                CreatedReviews = currentUser.CreatedReviews.ToList(),
                Following = currentUser.Following.ToList(),
                Followers = currentUser.Followers.ToList(),
                FollowingBusiness = currentUser.FollowingBusiness.ToList(),
                DateCreated = currentUser.DateCreated,
                OngoingOrders = currentUser.OngoingOrders.ToList(),
                OptionalUserParameters =
                {
                    ContactEmail = currentUser.OptionalUserParameters.ContactEmail?.ToArray(),
                    PhoneNumber = currentUser.OptionalUserParameters.PhoneNumber?.ToArray(),
                    Address = currentUser.OptionalUserParameters.Address?.ToArray(),
                },
                Checkout = currentUser.Checkout,
                CurrentAdmin = currentUser.CurrentAdmin.ToList(),
            };

            try
            {
                await _convertUserRepository.DeleteProducerAndAddDomainUser(currentUser, updatedUser);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Server failed to delete domain user and add producer to database due to an inner exception: {0}", ex.InnerException);
            }
        }

        public async Task ConvertUserToProducerAsync(string domainUserId)
        {
            var appUser = await _newUserRepository.ApplicationUserExistsByDomainUserId(domainUserId);
            if (!appUser)
            {
                throw new ArgumentException("Current user has an invalid DomainUserId, or there's more than one application user with the same domain user id.");
            }

            if (await _newUserRepository.ProducerExistsByDomainUserId(domainUserId))
            {
                throw new ArgumentException("User is already a producer.");
            }

            var currentUser = await _newUserRepository.GetDomainUserbyDomainUserId(domainUserId) ?? throw new ArgumentException($"Found no domain user with this id: {domainUserId}");

            var updatedUser = new Producer
            {
                UserGuid = currentUser.UserGuid,
                DisplayName = currentUser.DisplayName,
                FirstName = currentUser.FirstName,
                LastName = currentUser.LastName,
                PathToProfilePicture = currentUser.PathToProfilePicture,
                PathToBackgroundPicture = currentUser.PathToBackgroundPicture,
                CreatedReviews = currentUser.CreatedReviews.ToList(),
                Following = currentUser.Following.ToList(),
                Followers = currentUser.Followers.ToList(),
                FollowingBusiness = currentUser.FollowingBusiness.ToList(),
                DateCreated = currentUser.DateCreated,
                OngoingOrders = currentUser.OngoingOrders.ToList(),
                OptionalUserParameters =
                {
                    ContactEmail = currentUser.OptionalUserParameters.ContactEmail?.ToArray(),
                    PhoneNumber = currentUser.OptionalUserParameters.PhoneNumber?.ToArray(),
                    Address = currentUser.OptionalUserParameters.Address?.ToArray(),
                },
                Checkout = currentUser.Checkout,
                CurrentAdmin = currentUser.CurrentAdmin.ToList(),
            };

            try
            {
                await _convertUserRepository.DeleteDomainUserAndAddProducer(currentUser, updatedUser);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Server failed to delete domain user and add producer to database due to an inner exception: {0}", ex.InnerException);
            }
        }
    }
}
