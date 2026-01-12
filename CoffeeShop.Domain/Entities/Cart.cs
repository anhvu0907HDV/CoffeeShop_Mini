using CoffeeShop.Domain.Common;
namespace CoffeeShop.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public ICollection<CartItem> Items { get; set; } = new HashSet<CartItem>();
    }
}
