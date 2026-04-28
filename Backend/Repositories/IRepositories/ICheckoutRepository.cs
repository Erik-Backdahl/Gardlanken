using Backend.Models;

namespace Backend.Repositories.IRepositories
{
    public interface ICheckoutRepository
    {
        public Task<Checkout> GetOrCreateAsync(string userGuid);
        public Task<CheckoutItem> AddProductAsync(string userGuid, string productGuid, int quantity);
        public Task<bool> RemoveProductAsync(string userGuid, string productGuid);
        public Task ClearAsync(string userGuid);
    }
}
