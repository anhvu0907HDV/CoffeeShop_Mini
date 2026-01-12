using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Application.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public int? Discount { get; set; }
        public string ImageUrl { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
    }
    public class ProductListFilterDto : FilterBaseDto
    {
        // Filter theo Category
        public Guid? CategoryId { get; set; }

        // Filter theo khoảng giá
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Filter theo giảm giá
        public bool? HasDiscount { get; set; }

        // Filter theo trạng thái xóa mềm
        public bool? IsDeleted { get; set; }
    }
    public class ProductDetailDto
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public int? Discount { get; set; }
        public string ImageUrl { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
    }
    public class ProductCreateDto
    {
        [Required]
        public string ProductName { get; set; } = null!;
        [Required]
        public decimal Price { get; set; }
        public int? Discount { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
    }
    public class ProductUpdateDto
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public string ProductName { get; set; } = null!;
        [Required]
        public decimal Price { get; set; }
        public int? Discount { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
    }
}
