using Backend.Models;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;

namespace Backend.Services
{
    public class CheckoutService : ICheckoutService
    {
        private ICheckoutRepository checkoutRepository;
        public CheckoutService(ICheckoutRepository _checkoutRepository)
        {
            checkoutRepository = _checkoutRepository;
        }
        public async Task<Checkout> GetOrCreateAsync(string userGuid)
        {
            var checkout = await checkoutRepository.GetOrCreateAsync(userGuid);



            return checkout;
        }

        public async Task<CheckoutItem> AddProductAsync(string userGuid, string productGuid, int quantity) => throw new NotImplementedException();
        public async Task<bool> RemoveProductAsync(string userGuid, string productGuid) => throw new NotImplementedException();

        public async Task ClearAsync(string userGuid) => throw new NotImplementedException();
    }
}
