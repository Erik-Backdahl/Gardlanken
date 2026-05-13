using Backend.DTOs;
using Backend.Models;

namespace Backend.Services.IServices
{
    public interface ICheckoutService
    {
        public Task<CheckoutDTO> GetOrCreateCheckoutAsync(string userGuid);
        public Task<CheckoutItemDTO> AddProductAsync(string userGuid, string productGuid, int quantity);
        public Task RemoveProductAsync(string userGuid, string productGuid);
        public Task ClearAsync(string userGuid);
    }
}
