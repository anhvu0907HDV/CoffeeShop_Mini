
using CoffeeShop.Domain.Common;

namespace CoffeeShop.Domain.Entities
{
    public class Address : BaseEntity
    {
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public string ReceiverName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string AddressLine { get; set; } = null!;
    }
}
