using Microsoft.AspNetCore.Identity;


namespace LibraryManagementSystem.Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }


        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
