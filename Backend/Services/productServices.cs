using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Backend.Services.IServices;

namespace Backend.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<GetProductDto> CreateProductAsync(GetProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required");

            if (dto.PriceSek < 0)
                throw new ArgumentException("Price cannot be negative");

            var product = new Product
            {
                Title = dto.Title,
                OwnerGuid = dto.OwnerGuid,
                ImagePath = dto.ImagePath,
                Note = dto.Note,
                PriceSek = dto.PriceSek,
                CategoryId = dto.CategoryId,
                InStock = dto.InStock,
                OwnerNavigation = null!,
                CategoryNavigation = null!,
                Quantity = "0"
            };

            return await _productRepository.AddNewProduct(product);
        }

        public async Task<GetProductDto?> UpdateProductAsync(string productGuid, GetProductDto dto)
        {
            var updatedProduct = new Product
            {
                Title = dto.Title,
                OwnerGuid = dto.OwnerGuid,
                ImagePath = dto.ImagePath,
                Note = dto.Note,
                PriceSek = dto.PriceSek,
                CategoryId = dto.CategoryId,
                InStock = dto.InStock,
                OwnerNavigation = null!,
                CategoryNavigation = null!,
                Quantity = "0"
            };

            return await _productRepository.EditProduct(productGuid, updatedProduct);
        }

        public async Task<GetProductDto?> GetProductAsync(string productGuid)
        {
            return await _productRepository.GetProductInfo(productGuid);
        }

        public async Task<bool> DeleteProductAsync(string productGuid)
        {
            return await _productRepository.DeleteProduct(productGuid);
        }
    }
}