
using CoffeeShop.Application.DTOs;

namespace CoffeeShop.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetAllProductsAsync(ProductListFilterDto filterProductDto, Guid ownerId);
        Task<ProductDetailDto> GetProductDetailByIdAsync(Guid productId, Guid ownerId);
        Task<ProductDto> CreateProductAsync(ProductCreateDto createProductDto, Guid ownerId);
        Task<ProductDto> UpdateProductAsync(ProductUpdateDto updateProductDto, Guid ownerId);
        Task<string> DeleteProductAsync(Guid productId, Guid ownerId);

    }
}
