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

        public async Task CreateProductAsync(CreateOrUpdateProductDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required");

            if (dto.PriceSek < 0)
                throw new ArgumentException("Price cannot be negative");

            var product = new Product
            {
                ProductGuid = Guid.NewGuid().ToString(),
                Title = dto.Title,
                OwnerGuid = dto.OwnerGuid,
                PathToDisplayImage = dto.ImagePath,
                Note = dto.Note,
                PriceSek = dto.PriceSek,
                Categories = new List<Category>(),
                ProductType = dto.ProductType,
                InStock = dto.InStock,
                Quantity = dto.Quantity
            };

            foreach (var categoryDto in dto.Categories)
            {
                var category = await _productRepository.GetCategoryByIdAsync(categoryDto.Id);
                if (category != null)
                    product.Categories.Add(category);
            }

            await _productRepository.AddNewProduct(product);
        }

        public async Task UpdateProductAsync(string productGuid, CreateOrUpdateProductDTO dto)
        {
            var updatedProduct = new Product
            {
                ProductGuid = productGuid,
                Title = dto.Title,
                OwnerGuid = dto.OwnerGuid,
                PathToDisplayImage = dto.ImagePath,
                Note = dto.Note,
                PriceSek = dto.PriceSek,
                Categories = new List<Category>(),   // ← fixed: was incorrectly casting List<int>
                ProductType = dto.ProductType,
                InStock = dto.InStock,
                Quantity = dto.Quantity
            };

            foreach (var categoryDto in dto.Categories)
            {
                var category = await _productRepository.GetCategoryByIdAsync(categoryDto.Id);
                if (category != null)
                    updatedProduct.Categories.Add(category);
            }

            await _productRepository.EditProduct(productGuid, updatedProduct);
        }
        public async Task<ProductSpecificInfoDTO> GetSingleProductAsync(string productGuid)
        {
            return await _productRepository.GetProductInfo(productGuid);
        }
        /* public async Task<List<ProductLimitedInfoDTO>> GetManyProductsAsync(int numberOfProducts, string rekoRingGuid)
        { // WILL NOT BE USED MAYBE
            return await _productRepository.GetManyProductsAsync(numberOfProducts, rekoRingGuid);
        } */
        public async Task<List<ProductLimitedInfoDTO>> GetManyProductsByCategory(int numberOfProducts, string[] filterCategories)
        {
            return await _productRepository.GetManyProductsByCategoryAsync(numberOfProducts, filterCategories);
        }
        public async Task<List<ProductLimitedInfoDTO>> GetManyProductsByCategoryAndRekoRing(int numberOfProducts, string[] filterCategories, string rekoRingGuid)
        {
            return await _productRepository.GetManyProductsByCategoryAndRekoRingAsync(numberOfProducts, filterCategories, rekoRingGuid);
        }
        public async Task<bool> DeleteProductAsync(string userGuid, string productGuid)
        {
            return await _productRepository.DeleteProduct(productGuid);
        }
        public async Task<List<CategoryDTO>> GetAllCategoriesAsync()
        {
            return await _productRepository.GetAllCategoriesAsync();
        }
    }
}