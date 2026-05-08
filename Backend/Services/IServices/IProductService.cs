using Backend.DTOs;

namespace Backend.Services.IServices
{
    public interface IProductService
    {
        Task CreateProductAsync(CreateOrUpdateProductDTO dto);
        Task UpdateProductAsync(string productGuid, CreateOrUpdateProductDTO dto);
        Task<ProductSpecificInfoDTO> GetSingleProductAsync(string productGuid);
        Task<List<ProductLimitedInfoDTO>> GetFilteredProductsAsync(ProductFilterDTO filter);
        Task<bool> DeleteProductAsync(string userGuid, string productGuid);
        public Task<List<CategoryDTO>> GetAllCategoriesAsync();
    }
}