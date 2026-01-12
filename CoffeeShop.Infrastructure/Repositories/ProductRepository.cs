
using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces.Repositories;
using CoffeeShop.Domain.Entities;
using CoffeeShop.Infrastructure.Extensions;
using CoffeeShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;
        public async Task CreateProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<Product>> GetAllProductListFilterAsync(ProductListFilterDto filter, Guid ownerId)
        {
            IQueryable<Product> query = _context.Products
                .AsNoTracking()
                .Where(p => p.CreatedBy == ownerId && !p.IsDeleted);

            // Filter theo Category
            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

            // Filter theo giá
            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            // Filter theo discount
            if (filter.HasDiscount.HasValue)
            {
                if (filter.HasDiscount.Value)
                    query = query.Where(p => p.Discount.HasValue && p.Discount > 0);
                else
                    query = query.Where(p => !p.Discount.HasValue || p.Discount == 0);
            }

            // Search keyword (Name / Description)
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var keyword = filter.Keyword.Trim().ToLower();

                query = filter.KeywordField?.ToLower() switch
                {
                    "description" => query.Where(p =>
                        p.Description != null &&
                        p.Description.ToLower().Contains(keyword)),

                    _ => query.Where(p =>
                        p.ProductName.ToLower().Contains(keyword))
                };
            }

            // Paging + Sorting (xử lý trong extension)
            return await query.ToPagedResultAsync(filter);
        }


        public async Task<Product?> GetProductByIdAsync(Guid productId, Guid ownerId)
        {
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == productId && p.CreatedBy == ownerId && !p.IsDeleted);
        }

        public async Task<Product?> GetProductByNameAsync(string productName, Guid ownerId)
        {
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductName == productName && p.CreatedBy == ownerId && !p.IsDeleted);
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
    }
}
