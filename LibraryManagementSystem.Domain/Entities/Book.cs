using LibraryManagementSystem.Domain.Common;


namespace LibraryManagementSystem.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; } // شماره شابک
        public int PublishedYear { get; set; }
        public int StockQuantity { get; set; }

        public Guid CategoryId { get; set; }

        public virtual Category Category { get; set; }

    }
}
