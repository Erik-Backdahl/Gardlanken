using Backend.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Backend.Repositories.IRepositories
{
    public interface IProductRepository
    {
        public Task AddNewProduct(Product newProduct);
        public Task EditProduct(string ProductGuid, Product updatedProduct);
        public Task<List<ProductLimitedInfoDTO>> GetManyProductsAsync(int numberOfProducts, string rekoRingGuid);
        public Task<ProductSpecificInfoDTO> GetProductInfo(string productGuid);
        public Task<bool> DeleteProduct(string ProductId);
        public Task<List<ProductLimitedInfoDTO>> GetManyProductsByCategoryAsync(int numberOfProducts, string[] filterCategories);
        public Task<List<ProductLimitedInfoDTO>> GetManyProductsByCategoryAndRekoRingAsync(int numberOfProducts, string[] filterCategories, string rekoRingGuid);
        public Task<Category?> GetCategoryByIdAsync(int categoryId);
    }
}