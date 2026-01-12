
using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces.Repositories;
using CoffeeShop.Application.Interfaces.Services;

namespace CoffeeShop.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository; 
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductDto> CreateProductAsync(ProductCreateDto createProductDto, Guid ownerId)
        {
            var product = await _productRepository.CreateProductAsync(createProductDto, ownerId);
            return product;

        }

        public Task<string> DeleteProductAsync(Guid productId, Guid ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<ProductDto>> GetAllProductsAsync(ProductListFilterDto filterProductDto, Guid ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<ProductDetailDto> GetProductDetailByIdAsync(Guid productId, Guid ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<ProductDto> UpdateProductAsync(ProductUpdateDto updateProductDto, Guid ownerId)
        {
            throw new NotImplementedException();
        }
    }
}
