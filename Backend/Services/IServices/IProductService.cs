using Backend.DTOs;

namespace Backend.Services.IServices
{
    public interface IProductService
    {
        Task CreateProductAsync(CreateOrUpdateProductDTO dto);
        Task UpdateProductAsync(string productGuid, CreateOrUpdateProductDTO dto);
        Task<ProductSpecificInfoDTO> GetSingleProductAsync(string productGuid);
        /* Task<List<ProductLimitedInfoDTO>> GetManyProductsAsync(int numberOfProducts, string rekoRingGuid); */
        Task<List<ProductLimitedInfoDTO>> GetManyProductsByCategory(int numberOfProducts, string[] filterCategories);
        Task<List<ProductLimitedInfoDTO>> GetManyProductsByCategoryAndRekoRing(int numberOfProducts, string[] filterCategories, string rekoRingGuid);
        Task<bool> DeleteProductAsync(string userGuid, string productGuid);
        public Task<List<CategoryDTO>> GetAllCategoriesAsync();
    }
}