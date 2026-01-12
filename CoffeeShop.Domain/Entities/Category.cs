using CoffeeShop.Domain.Common;

namespace CoffeeShop.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }

}