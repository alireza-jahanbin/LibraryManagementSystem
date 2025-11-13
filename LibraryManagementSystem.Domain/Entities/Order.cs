using LibraryManagementSystem.Domain.Common;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid ApplicationUserId { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderType OrderType { get; set; }
        public decimal TotalPrice { get; set; }


        public DateTime? LoanDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();


    }
}
