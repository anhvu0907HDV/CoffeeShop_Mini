using Microsoft.AspNetCore.Identity;

namespace CoffeeShop.Domain.Entities
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public string? Description { get; set; }

        // Navigation property - liên kết với bảng trung gian Identity
        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new HashSet<ApplicationUserRole>();
    }
}
