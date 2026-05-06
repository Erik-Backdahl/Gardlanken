using Backend.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Backend.Repositories.IRepositories
{
    public interface IProductRepository
    {
        public Task<GetProductDto> AddNewProduct(Product newProduct);
        public Task<GetProductDto> EditProduct(string ProductGuid, Product updatedProduct);
        public Task<GetProductDto> GetProductInfo(string ProductGuid);
        public Task<bool> DeleteProduct(string ProductId);
    }
}