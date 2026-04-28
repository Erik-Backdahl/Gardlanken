using Backend.DTOs;
using Backend.Models;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class CheckoutRepository : ICheckoutRepository
    {
        private MaakerDbContext dbContext;
        public CheckoutRepository(MaakerDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        
        public async Task<Checkout> GetOrCreateAsync(string userGuid)
        {
            var checkout = await dbContext.Checkouts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserGuid == userGuid);

            if (checkout != null)
                return checkout;

            checkout = new Checkout
            {
                UserGuid = userGuid,
                Items = new List<CheckoutItem>()
            };

            dbContext.Checkouts.Add(checkout);
            await dbContext.SaveChangesAsync();
            return checkout;
        }

        public async Task<CheckoutItem> AddProductAsync(string userGuid, string productGuid, int quantity)
        {
            var checkout = await dbContext.Checkouts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserGuid == userGuid);

            if (checkout == null)
            {
                checkout = new Checkout
                {
                    UserGuid = userGuid,
                    Items = new List<CheckoutItem>()
                };
                dbContext.Checkouts.Add(checkout);
            }
            var checkoutProduct = checkout.Items.FirstOrDefault(cp => cp.ProductGuid == productGuid);
            if (checkoutProduct != null)
            {
                checkoutProduct.Quantity += quantity;
            }
            else
            {
                checkout.Items.Add(new CheckoutItem
                {
                    CheckoutGuid = checkout.CheckoutGuid,
                    ProductGuid = productGuid,
                    Quantity = quantity
                });
            }

            await dbContext.SaveChangesAsync();
            return checkout.Items.First(cp => cp.ProductGuid == productGuid);
        }

        public Task<bool> RemoveProductAsync(string userGuid, string productGuid) => throw new NotImplementedException();
        public async Task ClearAsync(string subjectId) => throw new NotImplementedException();



    }
}
