
using CoffeeShop.Application.DTOs;
using CoffeeShop.Domain.Entities;

namespace CoffeeShop.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<PagedResult<Product>> GetAllProductListFilterAsync(ProductListFilterDto filter, Guid ownerId);
        Task CreateProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(Guid productId, Guid ownerId);
        Task<Product?> GetProductByNameAsync(string productName, Guid ownerId);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(Product product);
    }
}
