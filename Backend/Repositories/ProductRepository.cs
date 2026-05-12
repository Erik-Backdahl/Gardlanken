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

        public async Task AddNewProduct(Product newProduct)
        {
            dbContext.Products.Add(newProduct);
            await dbContext.SaveChangesAsync();
        }
        public async Task EditProduct(string productGuid, Product updatedProduct)
        {
            var Product = await dbContext.Products
            .FirstOrDefaultAsync(p => p.ProductGuid == productGuid);

            if (Product == null)
                throw new KeyNotFoundException($"Product {productGuid} not found");

            Product.Title = updatedProduct.Title;
            Product.PathToDisplayImage = updatedProduct.PathToDisplayImage;
            Product.PriceSek = updatedProduct.PriceSek;
            Product.Categories = updatedProduct.Categories;
            Product.Note = updatedProduct.Note;
            Product.ProductType = updatedProduct.ProductType;
            Product.InStock = updatedProduct.InStock;
            Product.Quantity = updatedProduct.Quantity;

            await dbContext.SaveChangesAsync();
        }

        public async Task<ProductSpecificInfoDTO> GetProductInfo(string productGuid)
        {
            var product = await dbContext.Products
                .Include(p => p.OwnerNavigation)
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.ProductGuid == productGuid);

            if (product == null)
                throw new KeyNotFoundException();

            return new ProductSpecificInfoDTO
            {
                ProductGuid = product.ProductGuid,
                Title = product.Title,
                OwnerInfo = new OwnerInfoDTO
                {
                    OwnerGuid = product.OwnerNavigation.UserGuid,
                    OwnerName = product.OwnerNavigation.DisplayName,
                    PathToProfilePicture = product.OwnerNavigation.PathToProfilePicture
                },
                ImagePath = product.PathToDisplayImage,
                Note = product.Note,
                PriceSek = product.PriceSek,
                Categories = product.Categories.Select(c => new CategoryDTO
                {
                    Id = c.Id,
                    Title = c.Title
                }).ToList(),
                ProductType = product.ProductType,
                InStock = product.InStock,
                Quantity = product.Quantity
            };
        }
        public async Task<List<ProductLimitedInfoDTO>> GetFilteredProductsAsync(ProductFilterDTO filter)
        {
            var query = dbContext.Products
                .Include(p => p.Categories)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.RekoRingGuid))
            {
                query = query.Where(p =>
                    p.OwnerNavigation.RekoRings.Any(r => r.PlaceOfBusinessGuid == filter.RekoRingGuid));
            }

            if (!string.IsNullOrEmpty(filter.OwnerGuid))
                query = query.Where(p => p.OwnerGuid == filter.OwnerGuid);

            if (filter.Categories is { Length: > 0 })
            {
                var validCategories = filter.Categories
                    .Where(c => c != null)
                    .ToArray();

                if (validCategories.Length > 0)
                    query = query.Where(p =>
                        p.Categories.Any(c => validCategories.Contains(c.Title)));
            }

            if (filter.MinPriceSek.HasValue)
                query = query.Where(p => p.PriceSek >= filter.MinPriceSek.Value);

            if (filter.MaxPriceSek.HasValue)
                query = query.Where(p => p.PriceSek <= filter.MaxPriceSek.Value);

            if (filter.InStock.HasValue)
                query = query.Where(p => p.InStock == filter.InStock.Value);

            if (filter.ProductType.HasValue)
                query = query.Where(p => p.ProductType == filter.ProductType.Value);

            return await query
                .OrderBy(p => p.Title)
                .Take(filter.NumberOfProducts)
                .Select(p => new ProductLimitedInfoDTO
                {
                    ProductGuid = p.ProductGuid,
                    Title = p.Title,
                    OwnerGuid = p.OwnerGuid,
                    ImagePath = p.PathToDisplayImage,
                    PriceSek = p.PriceSek,
                    Categories = p.Categories.ToList(),
                    InStock = p.InStock
                })
                .ToListAsync();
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

        public async Task<Category?> GetCategoryByIdAsync(int categoryId)
        {
            return await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<List<CategoryDTO>> GetAllCategoriesAsync()
        {
            return await dbContext.Categories.Select(c => new CategoryDTO
            {
                Id = c.Id,
                Title = c.Title
            }).ToListAsync();
        }
    }
}

