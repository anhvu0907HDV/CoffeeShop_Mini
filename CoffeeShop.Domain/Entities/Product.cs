
using CoffeeShop.Domain.Common;

namespace CoffeeShop.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string ProductName { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int? Discount { get; set; }
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
    }

}
