using Backend.DTOs;
using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public MaakerDbContext dbContext;
        public ProductRepository(MaakerDbContext DbContext)
        {
            dbContext = DbContext;
        }

        public async Task<GetProductDto> AddNewProduct(Product newProduct)
        {
            dbContext.Products.Add(newProduct);
            await dbContext.SaveChangesAsync();

            return new GetProductDto
            {
                Title = newProduct.Title,
                OwnerGuid = newProduct.OwnerGuid,
                ImagePath = newProduct.ImagePath,
                Note = newProduct.Note,
                PriceSek = newProduct.PriceSek,
                CategoryId = newProduct.CategoryId,
                InStock = newProduct.InStock,
            };
        }
        public async Task<bool> DeleteProduct(string productGuid)
        {
            var Product = await dbContext.Products
                .FirstOrDefaultAsync(p => p.ProductGuid == productGuid);

            if (Product == null)
                return false;

            dbContext.Products.Remove(Product);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<GetProductDto> EditProduct(string productGuid, Product updatedProduct)
        {
            var Product = await dbContext.Products
            .FirstOrDefaultAsync(p => p.ProductGuid == productGuid);

            if (Product == null)
                return null!;

            Product.Title = updatedProduct.Title;
            Product.ImagePath = updatedProduct.ImagePath;
            Product.Note = updatedProduct.Note;
            Product.PriceSek = updatedProduct.PriceSek;
            Product.CategoryId = updatedProduct.CategoryId;
            Product.InStock = updatedProduct.InStock;

            await dbContext.SaveChangesAsync();

            return new GetProductDto
            {
                Title = Product.Title,
                OwnerGuid = Product.OwnerGuid,
                ImagePath = Product.ImagePath,
                Note = Product.Note,
                PriceSek = Product.PriceSek,
                CategoryId = Product.CategoryId,
                InStock = Product.InStock,
            };
        }

        public async Task<GetProductDto> GetProductInfo(string productGuid)
        {
            var Product = await dbContext.Products
            .Include(p => p.OwnerNavigation)
            .FirstOrDefaultAsync(p => p.ProductGuid == productGuid);

            if (Product == null)
                throw new KeyNotFoundException();

            return new GetProductDto
            {
                Title = Product.Title,
                OwnerGuid = Product.OwnerGuid,
                ImagePath = Product.ImagePath,
                Note = Product.Note,
                PriceSek = Product.PriceSek,
                CategoryId = Product.CategoryId,
                InStock = Product.InStock,
            };
        }
    }
}

