using CoffeeShop.Domain.Common;

namespace CoffeeShop.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public Guid AddressId { get; set; }
        public Address Address { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";

        public ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>();
    }

}
