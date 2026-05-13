using Backend.Models;

namespace Backend.Repositories.IRepositories
{
    public interface ICheckoutRepository
    {
        public Task<Checkout?> GetCheckoutAsync(string userGuid);
        public Task<Checkout> CreateCheckoutAsync(string userGuid);
        public Task<CheckoutItem> AddProductAsync(string userGuid, string productGuid, int quantity);
        public Task RemoveProductAsync(string checkoutItemGuid);
        public Task ClearAsync(string userGuid);
    }
}
