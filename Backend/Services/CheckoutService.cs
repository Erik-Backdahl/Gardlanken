using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;
using System.Reflection;

namespace Backend.Services
{
    public class CheckoutService : ICheckoutService
    {
        private ICheckoutRepository checkoutRepository;
        private IProductRepository productRepository;
        public CheckoutService(ICheckoutRepository _checkoutRepository, IProductRepository _productRepository)
        {
            checkoutRepository = _checkoutRepository;
            productRepository = _productRepository;
        }
        public async Task<CheckoutDTO> GetOrCreateCheckoutAsync(string userGuid)
        {
            if (string.IsNullOrWhiteSpace(userGuid))
                throw new ArgumentException("UserGuid is required.");

            var checkout = await checkoutRepository.GetCheckoutAsync(userGuid);

            if (checkout == null)
            {
                checkout = await checkoutRepository.CreateCheckoutAsync(userGuid);
                return new CheckoutDTO
                {
                    CheckoutGuid = checkout.CheckoutGuid,
                    UserGuid = checkout.UserGuid,
                    Items = null
                };
            }
            else
            {
                return new CheckoutDTO
                {
                    CheckoutGuid = checkout.CheckoutGuid,
                    UserGuid = checkout.UserGuid,
                    Items = checkout.Items.Select(item => new CheckoutItemDTO
                    {
                        CheckoutGuid = item.CheckoutGuid,
                        ProductGuid = item.ProductGuid,
                        Quantity = item.Quantity,
                        Title = item.Product?.Title,
                        PriceSek = item.Product?.PriceSek ?? 0
                    }).ToList()
                };
            }

        }

        public async Task<CheckoutItemDTO> AddProductAsync(string userGuid, string productGuid, int quantity)
        {
            if (string.IsNullOrWhiteSpace(userGuid))
                throw new ArgumentException("UserGuid cannot be null.");
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be more than 0.");

            var product = await productRepository.GetProductInfo(productGuid);
            if (product == null)
                throw new KeyNotFoundException($"Product {productGuid} not found.");

            var checkout = await checkoutRepository.GetCheckoutAsync(userGuid);
            var existingItem = checkout.Items.FirstOrDefault(i => i.ProductGuid == productGuid);
            var currentQuantity = existingItem?.Quantity ?? 0;

            if (quantity > currentQuantity && (!product.InStock || product.Quantity < quantity))
                throw new InvalidOperationException("Product is not available in sufficient quantity.");

            var item = await checkoutRepository.AddProductAsync(userGuid, productGuid, quantity);

            return new CheckoutItemDTO
            {
                CheckoutGuid = item.CheckoutGuid,
                ProductGuid = item.ProductGuid,
                Quantity = item.Quantity,
                Title = product.Title,
                PriceSek = product.PriceSek
            };
        }

        public async Task RemoveProductAsync(string userGuid, string productGuid)
        {
            if (string.IsNullOrWhiteSpace(userGuid))
                throw new ArgumentException("UserGuid cannot be null.");
            if (string.IsNullOrWhiteSpace(productGuid))
                throw new ArgumentException("ProductGuid cannot be null.");

            var checkout = await checkoutRepository.GetCheckoutAsync(userGuid);
            if (checkout == null)
                throw new KeyNotFoundException("Checkout hittades inte.");

            var checkoutItem = checkout.Items.FirstOrDefault(i => i.ProductGuid == productGuid);
            if (checkoutItem == null)
                throw new KeyNotFoundException("Produkten finns inte i checkouten.");

            await checkoutRepository.RemoveProductAsync(checkoutItem.CheckoutItemGuid);
        }

        public async Task ClearAsync(string userGuid)
        {
            if (string.IsNullOrWhiteSpace(userGuid))
                throw new ArgumentException("UserGuid cannot be null.");

            await checkoutRepository.ClearAsync(userGuid);
        }
    }
}
