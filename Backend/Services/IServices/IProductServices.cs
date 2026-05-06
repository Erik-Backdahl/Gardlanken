using Backend.DTOs;

namespace Backend.Services.IServices
{
    public interface IProductService
    {
        Task<GetProductDto> CreateProductAsync(GetProductDto dto);
        Task<GetProductDto?> UpdateProductAsync(string productGuid, GetProductDto dto);
        Task<GetProductDto?> GetProductAsync(string productGuid);
        Task<bool> DeleteProductAsync(string productGuid);
    }
}