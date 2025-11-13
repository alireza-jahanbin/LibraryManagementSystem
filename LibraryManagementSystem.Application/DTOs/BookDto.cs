namespace LibraryManagementSystem.Application.DTOs
{
    public class BookDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty; // شماره شابک
        public int PublishedYear { get; set; }
        public int StockQuantity { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
