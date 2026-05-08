using Backend.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Backend.Repositories.IRepositories
{
    public interface IProductRepository
    {
        public Task AddNewProduct(Product newProduct);
        public Task EditProduct(string ProductGuid, Product updatedProduct);
        public Task<ProductSpecificInfoDTO> GetProductInfo(string productGuid);
        public Task<List<ProductLimitedInfoDTO>> GetFilteredProductsAsync(ProductFilterDTO filter);
        public Task<bool> DeleteProduct(string ProductId);
        public Task<Category?> GetCategoryByIdAsync(int categoryId);
        public Task<List<CategoryDTO>> GetAllCategoriesAsync();
    }
}