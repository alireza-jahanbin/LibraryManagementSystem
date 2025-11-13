using LibraryManagementSystem.Domain.Common;

namespace LibraryManagementSystem.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public virtual Order Order { get; set; }


        public Guid BookId { get; set; }
        public virtual Book Book { get; set; }


        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
