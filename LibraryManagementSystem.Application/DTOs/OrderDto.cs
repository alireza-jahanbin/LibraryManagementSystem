namespace LibraryManagementSystem.Application.DTOs
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();

    }
}
