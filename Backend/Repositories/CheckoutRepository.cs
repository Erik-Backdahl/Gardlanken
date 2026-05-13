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
        
        public async Task<Checkout?> GetCheckoutAsync(string userGuid)
        {
            var checkout = await dbContext.Checkouts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserGuid == userGuid);

            return checkout;
        }

        public async Task<Checkout> CreateCheckoutAsync(string userGuid)
        {
            var checkout = new Checkout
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
            var checkout = await GetCheckoutAsync(userGuid);

            var checkoutItem = checkout.Items.FirstOrDefault(i => i.ProductGuid == productGuid);


            if (checkoutItem != null)
            {
                checkoutItem.Quantity += quantity;
            }
            else
            {
                checkoutItem = new CheckoutItem
                {
                    CheckoutGuid = checkout.CheckoutGuid,
                    ProductGuid = productGuid,
                    Quantity = quantity
                };
                checkout.Items.Add(checkoutItem);
            }

            await dbContext.SaveChangesAsync();
            return checkoutItem;
        }

        public async Task RemoveProductAsync(string checkoutItemGuid)
        {
            var checkoutItem = await dbContext.CheckoutItems
                .FindAsync(checkoutItemGuid);

            dbContext.CheckoutItems.Remove(checkoutItem!);
            await dbContext.SaveChangesAsync();
        }

        public async Task ClearAsync(string userGuid)
        {
            var checkout = await dbContext.Checkouts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserGuid == userGuid);

            if (checkout == null) return; // If checkout doesn't exist, nothing to clear
            
            checkout.Items.Clear();
            await dbContext.SaveChangesAsync();
        }

    }
}
